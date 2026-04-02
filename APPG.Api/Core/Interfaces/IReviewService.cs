using APPG.Api.Core.DTOs.Reviews;
using APPG.Api.Core.Entities;

namespace APPG.Api.Core.Interfaces;

public interface IReviewService
{
    Task<ReviewResponse> CreateAsync(CreateReviewRequest request, Guid userId, Role role, CancellationToken cancellationToken = default);
}
