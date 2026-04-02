namespace APPG.Api.Core.DTOs.Professionals;

public class ProfessionalDetailDto : ProfessionalListItemDto
{
    public required IEnumerable<CategoryDto> Categories { get; set; }
    public required IEnumerable<ReviewDto> RecentReviews { get; set; }
}
