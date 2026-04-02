using System.ComponentModel.DataAnnotations;
using APPG.Api.Core.Entities;

namespace APPG.Api.Core.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }
    
    [Required]
    public required string Password { get; set; }
    
    [Required]
    public required string FirstName { get; set; }
    
    [Required]
    public required string LastName { get; set; }
    
    [Required]
    public Role Role { get; set; }
}
