using APPG.Api.Core.Entities;
using APPG.Api.Core.Interfaces;
using APPG.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace APPG.Api.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }
}
