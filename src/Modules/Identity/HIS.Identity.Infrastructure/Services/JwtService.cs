using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Domain;
using HIS.Infrastructure.Common.Web;
using Microsoft.IdentityModel.Tokens;

namespace HIS.Identity.Infrastructure.Services;

public class JwtService(IConfiguration configuration) : IJwtService
{
    public (string Token, DateTime ExpiresAt) GenerateToken(SystemUser user, Guid sessionId)
    {
        var settings = configuration.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["SecretKey"]!));
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(settings.GetValue("ExpirationInMinutes", 60));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Oid.ToString()),
            new(ClaimTypes.NameIdentifier, user.Oid.ToString()),
            new(ClaimsPrincipalExtensions.SessionIdClaim, sessionId.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(now).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        if (user.RoleId is { } roleId)
            claims.Add(new Claim("role_id", roleId.ToString()));
        if (!string.IsNullOrWhiteSpace(user.Role?.Name))
            claims.Add(new Claim(ClaimTypes.Role, user.Role.Name));

        var token = new JwtSecurityToken(
            settings["Issuer"],
            settings["Audience"],
            claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
