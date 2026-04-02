using APPG.Api.Core.DTOs.Reviews;
using APPG.Api.Core.Entities;
using APPG.Api.Core.Exceptions;
using APPG.Api.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace APPG.Api.Infrastructure.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IProfessionalRepository _professionalRepository;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(
        IReviewRepository reviewRepository,
        IBookingRepository bookingRepository,
        IProfessionalRepository professionalRepository,
        ILogger<ReviewService> logger)
    {
        _reviewRepository = reviewRepository;
        _bookingRepository = bookingRepository;
        _professionalRepository = professionalRepository;
        _logger = logger;
    }

    public async Task<ReviewResponse> CreateAsync(CreateReviewRequest request, Guid userId, Role role, CancellationToken cancellationToken = default)
    {
        if (request.Rating < 1 || request.Rating > 5)
            throw new ValidationException("Rating must be between 1 and 5");

        var booking = await _bookingRepository.GetByIdAsync(request.BookingId, cancellationToken);
        if (booking == null)
            throw new NotFoundException("Booking not found");

        if (role != Role.ADMIN && booking.ClientId != userId)
            throw new ForbiddenException("Only the client of this booking can review it");

        if (booking.Status != BookingStatus.COMPLETED)
            throw new ValidationException("Booking must be completed before leaving a review");

        if (await _reviewRepository.ExistsByBookingIdAsync(booking.Id, cancellationToken))
            throw new ValidationException("A review already exists for this booking");

        await using var transaction = await _reviewRepository.BeginTransactionAsync(cancellationToken);

        try
        {
            var review = new Review
            {
                BookingId = booking.Id,
                ClientId = booking.ClientId,
                ProfessionalId = booking.ProfessionalId,
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _reviewRepository.CreateAsync(review, cancellationToken);
            
            // Se sincroniza hacia la base de datos la Review (SIN COMMIT AÚN) para usar su peso en AverageAsync
            await _reviewRepository.SaveChangesAsync(cancellationToken);

            var newAvg = await _reviewRepository.CalculateAverageRatingAsync(booking.ProfessionalId, cancellationToken);

            await _professionalRepository.UpdateProfessionalRatingAsync(booking.ProfessionalId, Math.Round(newAvg, 2), cancellationToken);
            
            await _reviewRepository.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Review {ReviewId} created for Booking {BookingId} by Client {ClientId}", review.Id, booking.Id, booking.ClientId);

            return new ReviewResponse
            {
                Id = review.Id,
                BookingId = review.BookingId,
                ClientId = review.ClientId,
                ProfessionalId = review.ProfessionalId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Transaction failed while creating Review for Booking {BookingId}", request.BookingId);
            throw;
        }
    }
}
