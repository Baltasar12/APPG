using System.Text.Json.Serialization;

namespace APPG.Api.Core.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Email { get; set; }
    
    [JsonIgnore]
    public required string PasswordHash { get; set; }
    
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public Role Role { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ProfessionalProfile? ProfessionalProfile { get; set; }
}
