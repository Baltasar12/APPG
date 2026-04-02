namespace APPG.Api.Core.Entities;

public class ProfessionalProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public string? Description { get; set; }
    public decimal? HourlyPrice { get; set; }
    
    // Almacena el rating (AVG de sus reviews)
    public double Rating { get; set; } = 0.0;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<ServiceCategory> Categories { get; set; } = new List<ServiceCategory>();
}
