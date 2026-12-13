using System.Security.Cryptography;
using System.Text;

namespace HIS.Identity.Domain;

public sealed class RefreshToken
{
    /// <summary>
    /// Two browser tabs may send the same token at the same moment. Within this window the second one is only
    /// refused; after it, using the token again means it was copied, and the whole session ends.
    /// </summary>
    public static readonly TimeSpan ReuseGrace = TimeSpan.FromSeconds(30);

    private RefreshToken() { }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid SessionId { get; private set; }
    public byte[] TokenHash { get; private set; } = [];
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UsedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    internal static (string Raw, RefreshToken Token) Create(Guid sessionId, DateTimeOffset now)
    {
        var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        return (raw, new RefreshToken { SessionId = sessionId, TokenHash = Hash(raw), CreatedAt = now });
    }

    public static byte[] Hash(string raw) => SHA512.HashData(Encoding.UTF8.GetBytes(raw));

    public void MarkUsed(DateTimeOffset now) => UsedAt = now;

    public bool IsStolen(DateTimeOffset now) => UsedAt is { } usedAt && now - usedAt > ReuseGrace;
}
