using System.Security.Claims;
using APPG.Api.Core.DTOs.Reviews;
using APPG.Api.Core.Entities;
using APPG.Api.Core.Exceptions;
using APPG.Api.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APPG.Api.Controllers;

[ApiController]
[Route("api/v1/reviews")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _service;

    public ReviewsController(IReviewService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest request, CancellationToken cancellationToken = default)
    {
        var (userId, role) = GetUserIdentity();
        
        var result = await _service.CreateAsync(request, userId, role, cancellationToken);
        
        return StatusCode(201, new { data = result });
    }

    private (Guid UserId, Role Role) GetUserIdentity()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            throw new UnauthorizedException("Invalid token");

        var roleStr = User.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrEmpty(roleStr) || !Enum.TryParse<Role>(roleStr, true, out var role))
            throw new UnauthorizedException("Invalid role");

        return (userId, role);
    }
}
