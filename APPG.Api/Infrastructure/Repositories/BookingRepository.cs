using APPG.Api.Core.DTOs.Bookings;
using APPG.Api.Core.Entities;
using APPG.Api.Core.Interfaces;
using APPG.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace APPG.Api.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;

    public BookingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<BookingResponse> Items, int Total)> GetPaginatedAsync(Guid userId, Role role, BookingStatus? status, int page, int limit, CancellationToken cancellationToken = default)
    {
        var query = _context.Bookings.AsNoTracking().AsQueryable();

        if (role == Role.CLIENT)
        {
            query = query.Where(b => b.ClientId == userId);
        }
        else if (role == Role.PROFESSIONAL)
        {
            query = query.Where(b => b.ProfessionalId == userId);
        }
        else if (role != Role.ADMIN)
        {
            return (Enumerable.Empty<BookingResponse>(), 0); // Failsafe
        }

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        var total = await query.CountAsync(cancellationToken);

        var maxPage = (int)Math.Ceiling((double)total / limit);
        if (maxPage == 0) maxPage = 1;
        if (page > maxPage) page = maxPage;

        var items = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(b => new BookingResponse
            {
                Id = b.Id,
                ProfessionalId = b.ProfessionalId,
                ClientId = b.ClientId,
                Description = b.Description,
                Status = b.Status,
                ScheduledDate = b.ScheduledDate,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt,
                HasReview = b.Review != null
            })
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // NO TIENE AsNoTracking() de diseño para ser utilizado en transiciones de mutacion seguras
        return await _context.Bookings
            .Include(b => b.Review)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task CreateAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        await _context.Bookings.AddAsync(booking, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
