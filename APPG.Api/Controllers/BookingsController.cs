using System.Security.Claims;
using APPG.Api.Core.DTOs.Bookings;
using APPG.Api.Core.Entities;
using APPG.Api.Core.Exceptions;
using APPG.Api.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APPG.Api.Controllers;

[ApiController]
[Route("api/v1/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _service;

    public BookingsController(IBookingService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] BookingStatus? status, [FromQuery] int page = 1, [FromQuery] int limit = 10, CancellationToken cancellationToken = default)
    {
        var (userId, role) = GetUserIdentity();
        var result = await _service.GetAllAsync(userId, role, status, page, limit, cancellationToken);
        
        return Ok(new
        {
            data = result.Data,
            meta = result.Meta
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var (userId, role) = GetUserIdentity();
        var result = await _service.GetByIdAsync(id, userId, role, cancellationToken);
        
        return Ok(new { data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request, CancellationToken cancellationToken = default)
    {
        var (userId, role) = GetUserIdentity();
        var result = await _service.CreateAsync(request, userId, role, cancellationToken);
        
        return StatusCode(201, new { data = result });
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateBookingStatusRequest request, CancellationToken cancellationToken = default)
    {
        var (userId, role) = GetUserIdentity();
        var result = await _service.UpdateStatusAsync(id, request, userId, role, cancellationToken);
        
        return Ok(new { data = result });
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
