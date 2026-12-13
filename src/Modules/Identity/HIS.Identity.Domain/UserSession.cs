namespace HIS.Identity.Domain;

/// <summary>One sign-in on one device. Access tokens carry its id and stop working once it ends.</summary>
public sealed class UserSession
{
    private readonly List<RefreshToken> _refreshTokens = [];

    private UserSession() { }

    public UserSession(Guid userId, DateTimeOffset now, TimeSpan lifetime, string? ipAddress, string? userAgent)
    {
        UserId = userId;
        CreatedAt = LastActivityAt = now;
        ExpiresAt = now.Add(lifetime);
        IpAddress = Truncate(ipAddress, 64);
        UserAgent = Truncate(userAgent, 512);
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset LastActivityAt { get; private set; }

    /// <summary>Fixed at sign-in. Refreshing does not extend it, so shared workstations sign out every shift.</summary>
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public string? RevokeReason { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens;

    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;

    /// <returns>The raw token for the client; only its hash is kept.</returns>
    public string IssueRefreshToken(DateTimeOffset now)
    {
        var (raw, token) = RefreshToken.Create(Id, now);
        _refreshTokens.Add(token);
        LastActivityAt = now;
        return raw;
    }

    public void Revoke(DateTimeOffset now, string reason)
    {
        RevokedAt ??= now;
        RevokeReason ??= reason;
    }

    private static string? Truncate(string? value, int length) => value?.Length > length ? value[..length] : value;
}
