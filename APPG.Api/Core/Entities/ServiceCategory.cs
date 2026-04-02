namespace APPG.Api.Core.Entities;

public class ServiceCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }

    // Navigation properties
    public ICollection<ProfessionalProfile> Professionals { get; set; } = new List<ProfessionalProfile>();
}
