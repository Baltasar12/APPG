using APPG.Api.Core.Entities;
using APPG.Api.Core.Interfaces;
using APPG.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace APPG.Api.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task<bool> ExistsByBookingIdAsync(Guid bookingId, CancellationToken cancellationToken = default)
    {
        return await _context.Reviews.AnyAsync(r => r.BookingId == bookingId, cancellationToken);
    }

    public async Task CreateAsync(Review review, CancellationToken cancellationToken = default)
    {
        await _context.Reviews.AddAsync(review, cancellationToken);
    }

    public async Task<double> CalculateAverageRatingAsync(Guid professionalUserId, CancellationToken cancellationToken = default)
    {
        var avg = await _context.Reviews
            .Where(r => r.ProfessionalId == professionalUserId)
            .AverageAsync(r => (double?)r.Rating, cancellationToken);
            
        return avg ?? 0.0;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
