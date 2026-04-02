using System.ComponentModel.DataAnnotations;

namespace APPG.Api.Core.DTOs.Auth;

public class LoginRequest
{
    [Required]
    public required string Email { get; set; }
    
    [Required]
    public required string Password { get; set; }
}
