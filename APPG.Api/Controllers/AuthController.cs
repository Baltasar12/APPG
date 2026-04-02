using APPG.Api.Core.DTOs.Auth;
using APPG.Api.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APPG.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return StatusCode(201, new { data = new { user = result.User, token = result.Token } });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return Ok(new { data = new { user = result.User, token = result.Token } });
    }
}
