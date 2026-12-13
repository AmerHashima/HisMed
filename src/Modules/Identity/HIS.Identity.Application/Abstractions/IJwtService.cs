using HIS.Identity.Domain;
using System.Security.Claims;

namespace HIS.Identity.Application.Abstractions;

public interface IJwtService
{
    string GenerateToken(SystemUser user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    Task<bool> IsTokenBlacklistedAsync(string token);
    Task BlacklistTokenAsync(string token, DateTime expiration);
}