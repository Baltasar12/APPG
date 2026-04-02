using System.Security.Claims;
using APPG.Api.Core.Exceptions;
using APPG.Api.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APPG.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMe()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(userIdStr))
            throw new UnauthorizedException("Invalid token");

        if (!Guid.TryParse(userIdStr, out var userId))
            throw new UnauthorizedException("Invalid token format");

        var result = await _userService.GetByIdAsync(userId);
        return Ok(new { data = result });
    }
}
