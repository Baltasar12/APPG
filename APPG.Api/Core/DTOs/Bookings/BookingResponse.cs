using APPG.Api.Core.Entities;

namespace APPG.Api.Core.DTOs.Bookings;

public class BookingResponse
{
    public Guid Id { get; set; }
    public Guid ProfessionalId { get; set; }
    public Guid ClientId { get; set; }
    public required string Description { get; set; }
    public BookingStatus Status { get; set; }
    public DateTime ScheduledDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool HasReview { get; set; }
}
