using System.Security.Claims;
using HIS.SharedKernel;

namespace HIS.Infrastructure.Common.Web;

/// <summary>The signed-in user of the current request; empty at startup and for anonymous requests.</summary>
internal sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid? UserId => accessor.HttpContext?.User.GetUserId();

    public string? UserName => accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);
}

public static class ClaimsPrincipalExtensions
{
    public const string SessionIdClaim = "session_id";

    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub"));

    public static Guid? GetSessionId(this ClaimsPrincipal principal) => Parse(principal.FindFirstValue(SessionIdClaim));

    private static Guid? Parse(string? value) => Guid.TryParse(value, out var id) ? id : null;
}
