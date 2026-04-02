namespace APPG.Api.Core.DTOs.Professionals;

public class ReviewDto
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}
