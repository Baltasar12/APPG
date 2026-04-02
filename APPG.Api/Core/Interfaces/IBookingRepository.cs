using APPG.Api.Core.DTOs.Bookings;
using APPG.Api.Core.Entities;

namespace APPG.Api.Core.Interfaces;

public interface IBookingRepository
{
    Task<(IEnumerable<BookingResponse> Items, int Total)> GetPaginatedAsync(Guid userId, Role role, BookingStatus? status, int page, int limit, CancellationToken cancellationToken = default);
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task CreateAsync(Booking booking, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
