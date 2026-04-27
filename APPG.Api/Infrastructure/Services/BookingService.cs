using APPG.Api.Core.DTOs;
using APPG.Api.Core.DTOs.Bookings;
using APPG.Api.Core.Entities;
using APPG.Api.Core.Exceptions;
using APPG.Api.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace APPG.Api.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _repository;
    private readonly IProfessionalRepository _professionalRepository;
    private readonly ILogger<BookingService> _logger;

    public BookingService(IBookingRepository repository, IProfessionalRepository professionalRepository, ILogger<BookingService> logger)
    {
        _repository = repository;
        _professionalRepository = professionalRepository;
        _logger = logger;
    }

    public async Task<PagedResult<BookingResponse>> GetAllAsync(Guid userId, Role role, BookingStatus? status, int page, int limit, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (limit < 1) limit = 10;
        if (limit > 50) limit = 50;

        var (items, total) = await _repository.GetPaginatedAsync(userId, role, status, page, limit, cancellationToken);

        var maxPage = (int)Math.Ceiling((double)total / limit);
        if (maxPage == 0) maxPage = 1;
        if (page > maxPage) page = maxPage;

        return new PagedResult<BookingResponse>
        {
            Data = items,
            Meta = new Meta { Total = total, Page = page, Limit = limit }
        };
    }

    public async Task<BookingResponse> GetByIdAsync(Guid id, Guid userId, Role role, CancellationToken cancellationToken = default)
    {
        var booking = await _repository.GetByIdAsync(id, cancellationToken);
        
        if (booking == null)
            throw new NotFoundException("Booking not found");

        ValidateOwnership(booking, userId, role);

        return MapToResponse(booking);
    }

    public async Task<BookingResponse> CreateAsync(CreateBookingRequest request, Guid clientId, Role role, CancellationToken cancellationToken = default)
    {
        if (role != Role.CLIENT)
            throw new ForbiddenException("Only clients can create bookings");

        if (request.ScheduledDate <= DateTime.UtcNow)
            throw new ValidationException("Scheduled date must be in the future");

        Console.WriteLine($"Incoming ID: {request.ProfessionalProfileId}");
        var profInfo = await _professionalRepository.GetByIdWithDetailsAsync(request.ProfessionalProfileId, cancellationToken);
        Console.WriteLine($"Found: {profInfo != null}");
        
        if (profInfo == null)
            throw new ValidationException("Invalid professional ID");

        var booking = new Booking
        {
            ClientId = clientId,
            ProfessionalId = profInfo.UserId,
            Description = request.Description,
            ScheduledDate = request.ScheduledDate,
            Status = BookingStatus.PENDING,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _repository.CreateAsync(booking, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Booking {BookingId} created by Client {ClientId}", booking.Id, clientId);

        return MapToResponse(booking);
    }

    public async Task<BookingResponse> UpdateStatusAsync(Guid id, UpdateBookingStatusRequest request, Guid userId, Role role, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(typeof(BookingStatus), request.Status))
            throw new ValidationException("Invalid status value");

        var booking = await _repository.GetByIdAsync(id, cancellationToken);
        
        if (booking == null)
            throw new NotFoundException("Booking not found");

        ValidateOwnership(booking, userId, role);

        var expectedCurrentStatus = booking.Status;
        
        ValidateStateTransition(expectedCurrentStatus, request.Status, role);

        // Prevención de race condition en tiempo de memoria
        if (booking.Status != expectedCurrentStatus)
            throw new ValidationException("Booking state changed, retry operation");

        _logger.LogInformation(
            "Booking {BookingId} changed from {OldStatus} to {NewStatus} by {UserId}",
            booking.Id,
            expectedCurrentStatus,
            request.Status,
            userId
        );

        booking.Status = request.Status;
        booking.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(booking);
    }

    private void ValidateOwnership(Booking booking, Guid userId, Role role)
    {
        // Administradores pueden brincarse la regla
        if (role != Role.ADMIN && booking.ClientId != userId && booking.ProfessionalId != userId)
            throw new ForbiddenException("Access denied");
    }

    private void ValidateStateTransition(BookingStatus current, BookingStatus target, Role role)
    {
        if (current == target)
            throw new ValidationException("Booking is already in the requested state");

        switch (current)
        {
            case BookingStatus.PENDING:
                if (target == BookingStatus.ACCEPTED || target == BookingStatus.REJECTED)
                {
                    if (role != Role.PROFESSIONAL)
                        throw new ForbiddenException("Only professional can accept or reject a pending booking");
                }
                else if (target == BookingStatus.CANCELLED)
                {
                    // Ambos permitidos (CLIENT OR PROFESSIONAL)
                }
                else
                {
                    throw new ValidationException("Invalid state transition from PENDING");
                }
                break;

            case BookingStatus.ACCEPTED:
                if (target == BookingStatus.COMPLETED || target == BookingStatus.CANCELLED)
                {
                    // Ambos permitidos (CLIENT OR PROFESSIONAL)
                }
                else
                {
                    throw new ValidationException("Invalid state transition from ACCEPTED");
                }
                break;

            case BookingStatus.REJECTED:
            case BookingStatus.COMPLETED:
            case BookingStatus.CANCELLED:
                throw new ValidationException($"Booking is in terminal state: {current}");

            default:
                throw new ValidationException("Invalid state transition");
        }
    }

    private static BookingResponse MapToResponse(Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            ProfessionalId = booking.ProfessionalId,
            ClientId = booking.ClientId,
            Description = booking.Description,
            Status = booking.Status,
            ScheduledDate = booking.ScheduledDate,
            CreatedAt = booking.CreatedAt,
            UpdatedAt = booking.UpdatedAt,
            HasReview = booking.Review != null
        };
    }
}
