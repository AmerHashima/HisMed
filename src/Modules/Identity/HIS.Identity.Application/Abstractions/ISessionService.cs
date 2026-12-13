using HIS.Identity.Contracts.Auth;
using HIS.Identity.Domain;

namespace HIS.Identity.Application.Abstractions;

public interface ISessionService
{
    Task<AuthResponseDto> OpenAsync(SystemUser user, CancellationToken cancellationToken = default);

    /// <returns>Null when the token is unknown, already used, or its session or user is no longer active.</returns>
    Task<AuthResponseDto?> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task RevokeAsync(Guid userId, Guid sessionId, string reason, CancellationToken cancellationToken = default);

    Task RevokeAllAsync(Guid userId, string reason, Guid? exceptSessionId = null, CancellationToken cancellationToken = default);
}
