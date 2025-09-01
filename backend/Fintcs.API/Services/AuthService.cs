
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Fintcs.API.Data;
using Fintcs.API.DTOs;

namespace Fintcs.API.Services;

public class AuthService : IAuthService
{
    private readonly FintcsDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(FintcsDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        // Check SuperAdmin first
        var superAdmin = await _context.SuperAdmins
            .FirstOrDefaultAsync(sa => sa.Username == request.Username);

        if (superAdmin != null && BCrypt.Net.BCrypt.Verify(request.Password, superAdmin.PasswordHash))
        {
            var token = GenerateJwtToken(superAdmin.Username, "SuperAdmin", null);
            return new LoginResponseDto
            {
                Token = token,
                Role = "SuperAdmin",
                Name = superAdmin.Username,
                SocietyId = null
            };
        }

        // Check AppUser
        var user = await _context.AppUsers
            .Include(u => u.Society)
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user != null && BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            var token = GenerateJwtToken(user.Username, user.Role, user.SocietyId);
            return new LoginResponseDto
            {
                Token = token,
                Role = user.Role,
                Name = user.Name,
                SocietyId = user.SocietyId
            };
        }

        return null;
    }

    private string GenerateJwtToken(string username, string role, int? societyId)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expiryMinutes = int.Parse(jwtSettings["ExpiryMinutes"]);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        if (societyId.HasValue)
        {
            claims.Add(new Claim("SocietyId", societyId.Value.ToString()));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
