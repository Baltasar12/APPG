namespace APPG.Api.Core.Entities;

public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid ProfessionalId { get; set; }
    public User Professional { get; set; } = null!;
    
    public Guid ClientId { get; set; }
    public User Client { get; set; } = null!;
    
    public required string Description { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.PENDING;
    
    public DateTime ScheduledDate { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // A Booking can have at most one Review
    public Review? Review { get; set; }
}
