namespace APPG.Api.Core.DTOs.Professionals;

public class ProfessionalListItemDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string FullName { get; set; }
    public string? Description { get; set; }
    public double Rating { get; set; }
    public decimal? HourlyPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
