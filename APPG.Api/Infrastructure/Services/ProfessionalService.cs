using APPG.Api.Core.DTOs;
using APPG.Api.Core.DTOs.Professionals;
using APPG.Api.Core.Exceptions;
using APPG.Api.Core.Interfaces;

namespace APPG.Api.Infrastructure.Services;

public class ProfessionalService : IProfessionalService
{
    private readonly IProfessionalRepository _repository;

    public ProfessionalService(IProfessionalRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<ProfessionalListItemDto>> GetAllAsync(string? search, Guid? categoryId, int page, int limit, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (limit < 1) limit = 10;
        if (limit > 50) limit = 50;

        var (items, total) = await _repository.GetPaginatedAsync(search, categoryId, page, limit, cancellationToken);
        
        // Sincronizar 'page' consumida en caso de Overflow mitigado por repository
        var maxPage = (int)Math.Ceiling((double)total / limit);
        if (maxPage == 0) maxPage = 1;
        if (page > maxPage) page = maxPage;

        return new PagedResult<ProfessionalListItemDto>
        {
            Data = items,
            Meta = new Meta
            {
                Total = total,
                Page = page,
                Limit = limit
            }
        };
    }

    public async Task<ProfessionalDetailDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var profile = await _repository.GetByIdWithDetailsAsync(id, cancellationToken);
        
        if (profile == null)
            throw new NotFoundException("Professional not found.");

        var recentReviews = await _repository.GetRecentReviewsAsync(profile.UserId, 5, cancellationToken);
        profile.RecentReviews = recentReviews;

        return profile;
    }
}
