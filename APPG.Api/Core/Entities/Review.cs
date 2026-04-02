namespace APPG.Api.Core.Entities;

public class Review
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    // El Booking está directamente ligado al Review y el Review sólo pertenece a un Booking.
    public Guid BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    
    public Guid ClientId { get; set; }
    public User Client { get; set; } = null!;
    
    public Guid ProfessionalId { get; set; }
    public ProfessionalProfile ProfessionalProfile { get; set; } = null!;
    
    public int Rating { get; set; } // 1 a 5
    public string? Comment { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
