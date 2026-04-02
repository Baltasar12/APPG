using APPG.Api.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APPG.Api.Controllers;

[ApiController]
[Route("api/v1/professionals")]
public class ProfessionalsController : ControllerBase
{
    private readonly IProfessionalService _service;

    public ProfessionalsController(IProfessionalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] Guid? categoryId, [FromQuery] int page = 1, [FromQuery] int limit = 10, CancellationToken cancellationToken = default)
    {
        var result = await _service.GetAllAsync(search, categoryId, page, limit, cancellationToken);
        
        return Ok(new
        {
            data = result.Data,
            meta = result.Meta
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        
        return Ok(new
        {
            data = result
        });
    }
}
