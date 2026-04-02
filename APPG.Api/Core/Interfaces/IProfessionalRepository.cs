using APPG.Api.Core.DTOs.Professionals;

namespace APPG.Api.Core.Interfaces;

public interface IProfessionalRepository
{
    Task<(IEnumerable<ProfessionalListItemDto> Items, int Total)> GetPaginatedAsync(string? search, Guid? categoryId, int page, int limit, CancellationToken cancellationToken = default);
    Task<ProfessionalDetailDto?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReviewDto>> GetRecentReviewsAsync(Guid professionalUserId, int count, CancellationToken cancellationToken = default);
    Task UpdateProfessionalRatingAsync(Guid professionalUserId, double newRating, CancellationToken cancellationToken = default);
    Task CreateAsync(APPG.Api.Core.Entities.ProfessionalProfile profile, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
