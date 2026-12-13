using HIS.Identity.Domain;

namespace HIS.Identity.Application.Abstractions;

public interface IJwtService
{
    (string Token, DateTime ExpiresAt) GenerateToken(SystemUser user, Guid sessionId);
}
