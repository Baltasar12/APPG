using APPG.Api.Core.DTOs;
using APPG.Api.Core.DTOs.Professionals;

namespace APPG.Api.Core.Interfaces;

public interface IProfessionalService
{
    Task<PagedResult<ProfessionalListItemDto>> GetAllAsync(string? search, Guid? categoryId, int page, int limit, CancellationToken cancellationToken = default);
    Task<ProfessionalDetailDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
