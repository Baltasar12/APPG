using System.ComponentModel.DataAnnotations;

namespace APPG.Api.Core.DTOs.Bookings;

public class CreateBookingRequest
{
    [Required]
    public Guid ProfessionalId { get; set; }
    
    [Required]
    [MaxLength(1000)]
    public required string Description { get; set; }
    
    [Required]
    public DateTime ScheduledDate { get; set; }
}
