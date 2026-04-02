using APPG.Api.Core.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace APPG.Api.Core.Interfaces;

public interface IReviewRepository
{
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByBookingIdAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task CreateAsync(Review review, CancellationToken cancellationToken = default);
    Task<double> CalculateAverageRatingAsync(Guid professionalUserId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
