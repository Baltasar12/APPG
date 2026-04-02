using APPG.Api.Core.DTOs.Auth;

namespace APPG.Api.Core.Interfaces;

public interface IUserService
{
    Task<UserResponse> GetByIdAsync(Guid userId);
}
