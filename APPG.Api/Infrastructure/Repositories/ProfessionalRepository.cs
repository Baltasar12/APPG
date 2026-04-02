using APPG.Api.Core.DTOs.Professionals;
using APPG.Api.Core.Interfaces;
using APPG.Api.Infrastructure.Data;
using APPG.Api.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace APPG.Api.Infrastructure.Repositories;

public class ProfessionalRepository : IProfessionalRepository
{
    private readonly AppDbContext _context;

    public ProfessionalRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<ProfessionalListItemDto> Items, int Total)> GetPaginatedAsync(string? search, Guid? categoryId, int page, int limit, CancellationToken cancellationToken = default)
    {
        var query = _context.ProfessionalProfiles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            var predicate = TextSearchHelper.BuildSearchExpression(search);
            query = query.Where(predicate);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.Categories.Any(c => c.Id == categoryId));
        }

        // DECISION CONSCIENTE: Doble Query es necesaria para mantener la fidelidad de paginación
        var total = await query.CountAsync(cancellationToken);

        // Prevenir Page Overflow
        var maxPage = (int)Math.Ceiling((double)total / limit);
        if (maxPage == 0) maxPage = 1;
        if (page > maxPage) page = maxPage;

        var rawItems = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(p => new
            {
                p.Id,
                p.UserId,
                p.User.FirstName,
                p.User.LastName,
                p.Description,
                p.Rating,
                p.HourlyPrice,
                p.CreatedAt,
                p.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        // Mapeo local (In-Memory) de lógica que no debería residir en SQL puro
        var items = rawItems.Select(p => new ProfessionalListItemDto
        {
            Id = p.Id,
            UserId = p.UserId,
            FullName = $"{p.FirstName} {p.LastName}".Trim(),
            Description = p.Description,
            Rating = p.Rating,
            HourlyPrice = p.HourlyPrice,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        });

        return (items, total);
    }

    public async Task<ProfessionalDetailDto?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var rawProfile = await _context.ProfessionalProfiles
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new 
            {
                p.Id,
                p.UserId,
                p.User.FirstName,
                p.User.LastName,
                p.Description,
                p.Rating,
                p.HourlyPrice,
                p.CreatedAt,
                p.UpdatedAt,
                Categories = p.Categories.Select(c => new CategoryDto { Id = c.Id, Name = c.Name }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
            
        if (rawProfile == null) return null;

        return new ProfessionalDetailDto
        {
            Id = rawProfile.Id,
            UserId = rawProfile.UserId,
            FullName = $"{rawProfile.FirstName} {rawProfile.LastName}".Trim(),
            Description = rawProfile.Description,
            Rating = rawProfile.Rating,
            HourlyPrice = rawProfile.HourlyPrice,
            CreatedAt = rawProfile.CreatedAt,
            UpdatedAt = rawProfile.UpdatedAt,
            Categories = rawProfile.Categories,
            RecentReviews = new List<ReviewDto>() 
        };
    }

    public async Task<IEnumerable<ReviewDto>> GetRecentReviewsAsync(Guid professionalUserId, int count, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Where(r => r.ProfessionalId == professionalUserId)
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment
            })
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateProfessionalRatingAsync(Guid professionalUserId, double newRating, CancellationToken cancellationToken = default)
    {
        var profile = await _context.ProfessionalProfiles.FirstOrDefaultAsync(p => p.UserId == professionalUserId, cancellationToken);
        if (profile != null)
        {
            profile.Rating = newRating;
        }
    }

    public async Task CreateAsync(APPG.Api.Core.Entities.ProfessionalProfile profile, CancellationToken cancellationToken = default)
    {
        await _context.ProfessionalProfiles.AddAsync(profile, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
