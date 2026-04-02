using APPG.Api.Core.Entities;

namespace APPG.Api.Core.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
}
