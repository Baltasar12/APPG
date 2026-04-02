using APPG.Api.Core.DTOs.Auth;
using APPG.Api.Core.Exceptions;
using APPG.Api.Core.Interfaces;

namespace APPG.Api.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> GetByIdAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException("User not found.");
        }

        return UserResponse.FromEntity(user);
    }
}
