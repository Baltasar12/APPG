using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using APPG.Api.Core.DTOs.Auth;
using APPG.Api.Core.Entities;
using APPG.Api.Core.Exceptions;
using APPG.Api.Core.Interfaces;
using APPG.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using BCrypt.Net;

namespace APPG.Api.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IProfessionalRepository _professionalRepository;

    public AuthService(AppDbContext context, IConfiguration configuration, IProfessionalRepository professionalRepository)
    {
        _context = context;
        _configuration = configuration;
        _professionalRepository = professionalRepository;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.ToLower().Trim();

        // 1. Validar unicidad del email
        var exists = await _context.Users.AnyAsync(u => u.Email.ToLower() == email);
        if (exists)
        {
            throw new ValidationException("Email is already in use.");
        }

        // 2. Hash Password usando BCrypt
        var passwordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(request.Password);

        // 3. Crear entidad User
        var user = new User
        {
            Email = email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = request.Role
        };

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            if (user.Role == Role.PROFESSIONAL)
            {
                var profile = new ProfessionalProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _professionalRepository.CreateAsync(profile);
                await _professionalRepository.SaveChangesAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        // 4. Generar Token
        var token = GenerateJwtToken(user);

        return new AuthResponse
        {
            User = UserResponse.FromEntity(user),
            Token = token
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.ToLower().Trim();

        // 1. Buscar usuario
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
        if (user == null)
        {
            throw new ValidationException("Invalid credentials.");
        }

        // 2. Verificar hash
        var isPasswordValid = BCrypt.Net.BCrypt.EnhancedVerify(request.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            throw new ValidationException("Invalid credentials.");
        }

        // 3. Generar token
        var token = GenerateJwtToken(user);

        return new AuthResponse
        {
            User = UserResponse.FromEntity(user),
            Token = token
        };
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings.GetValue<string>("SecretKey");
        var issuer = jwtSettings.GetValue<string>("Issuer");
        var audience = jwtSettings.GetValue<string>("Audience");
        var expiryMinutes = jwtSettings.GetValue<int>("ExpiryMinutes");

        var key = Encoding.ASCII.GetBytes(secretKey!);

        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
