using AutoMapper;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Contracts;
using HIS.Identity.Contracts.Auth;
using HIS.Identity.Contracts.SystemUsers;
using HIS.Identity.Domain;
using HIS.Identity.Infrastructure.Persistence;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Identity.Infrastructure.Services;

internal sealed class SessionService(
    IdentityDbContext db,
    HISDbContext shared,
    IJwtService jwt,
    IMapper mapper,
    IConfiguration configuration,
    IHttpContextAccessor http,
    ILogger<SessionService> logger) : ISessionService, ISessionValidator
{
    private const double DefaultLifetimeHours = 12;

    public async Task<AuthResponseDto> OpenAsync(SystemUser user, CancellationToken cancellationToken = default)
    {
        var lifetime = TimeSpan.FromHours(configuration.GetValue("JwtSettings:SessionLifetimeHours", DefaultLifetimeHours));
        var request = http.HttpContext;
        var session = new UserSession(
            user.Oid,
            DateTimeOffset.UtcNow,
            lifetime,
            request?.Connection.RemoteIpAddress?.ToString(),
            request?.Request.Headers.UserAgent.ToString());
        var refreshToken = session.IssueRefreshToken(DateTimeOffset.UtcNow);

        db.Sessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);
        return await RespondAsync(user.Oid, session, refreshToken, cancellationToken)
            ?? throw new InvalidOperationException("The user of the new session does not exist.");
    }

    public async Task<AuthResponseDto?> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var hash = RefreshToken.Hash(refreshToken);
        var token = await db.RefreshTokens.SingleOrDefaultAsync(item => item.TokenHash == hash, cancellationToken);
        if (token is null)
            return null;

        var session = await db.Sessions.SingleAsync(item => item.Id == token.SessionId, cancellationToken);
        if (!session.IsActive(now))
            return null;

        if (token.UsedAt is not null)
        {
            if (token.IsStolen(now))
            {
                logger.LogWarning("Refresh token reuse detected; session {SessionId} was ended", session.Id);
                session.Revoke(now, "Refresh token reused");
                await db.SaveChangesAsync(cancellationToken);
            }

            return null;
        }

        token.MarkUsed(now);
        var replacement = session.IssueRefreshToken(now);
        if (await RespondAsync(session.UserId, session, replacement, cancellationToken) is not { } response)
            return null;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request used the same token first; its answer is the valid one.
            return null;
        }

        return response;
    }

    public async Task RevokeAsync(Guid userId, Guid sessionId, string reason, CancellationToken cancellationToken = default)
    {
        var session = await db.Sessions.SingleOrDefaultAsync(
            item => item.Id == sessionId && item.UserId == userId, cancellationToken);
        session?.Revoke(DateTimeOffset.UtcNow, reason);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RevokeAllAsync(
        Guid userId, string reason, Guid? exceptSessionId = null, CancellationToken cancellationToken = default)
    {
        var sessions = await db.Sessions
            .Where(session => session.UserId == userId && session.RevokedAt == null && session.Id != exceptSessionId)
            .ToListAsync(cancellationToken);
        foreach (var session in sessions)
            session.Revoke(DateTimeOffset.UtcNow, reason);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> IsActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        return db.Sessions.AnyAsync(
            session => session.Id == sessionId && session.UserId == userId && session.RevokedAt == null && session.ExpiresAt > now,
            cancellationToken);
    }

    /// <returns>Null when the user was deleted or deactivated.</returns>
    private async Task<AuthResponseDto?> RespondAsync(
        Guid userId, UserSession session, string refreshToken, CancellationToken cancellationToken)
    {
        // Read again with the role: the token and the response both carry its name.
        var user = await shared.Set<SystemUser>().AsNoTracking()
            .Include(item => item.Role)
            .SingleOrDefaultAsync(item => item.Oid == userId && item.IsActive && !item.IsDeleted, cancellationToken);
        if (user is null)
            return null;

        var (token, expiresAt) = jwt.GenerateToken(user, session.Id);
        return new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            Expires = expiresAt,
            User = mapper.Map<SystemUserDto>(user)
        };
    }
}
