using APPG.Api.Core.DTOs;
using APPG.Api.Core.DTOs.Bookings;
using APPG.Api.Core.Entities;

namespace APPG.Api.Core.Interfaces;

public interface IBookingService
{
    Task<PagedResult<BookingResponse>> GetAllAsync(Guid userId, Role role, BookingStatus? status, int page, int limit, CancellationToken cancellationToken = default);
    Task<BookingResponse> GetByIdAsync(Guid id, Guid userId, Role role, CancellationToken cancellationToken = default);
    Task<BookingResponse> CreateAsync(CreateBookingRequest request, Guid clientId, Role role, CancellationToken cancellationToken = default);
    Task<BookingResponse> UpdateStatusAsync(Guid id, UpdateBookingStatusRequest request, Guid userId, Role role, CancellationToken cancellationToken = default);
}
