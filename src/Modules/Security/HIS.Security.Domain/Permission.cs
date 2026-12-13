namespace HIS.Security.Domain;

/// <summary>
/// One row per permission known to the code. The catalog in Contracts is the source; the table exists so that
/// grants have something to reference and so that a release can tell which permissions are new.
/// </summary>
public sealed class Permission
{
    public string Code { get; init; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string ModuleCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public sealed class RolePermission
{
    public Guid RoleId { get; init; }
    public string PermissionCode { get; init; } = string.Empty;
    public DateTimeOffset GrantedAt { get; init; }
    public Guid? GrantedBy { get; init; }
}

public enum PermissionEffect
{
    Allow = 1,
    Deny = 2
}

/// <summary>An exception to the user's role: a permission added or taken away, optionally for a limited period.</summary>
public sealed class UserPermission
{
    public Guid UserId { get; init; }
    public string PermissionCode { get; init; } = string.Empty;
    public PermissionEffect Effect { get; init; }
    public DateTimeOffset? ValidFrom { get; init; }
    public DateTimeOffset? ValidTo { get; init; }
    public DateTimeOffset GrantedAt { get; init; }
    public Guid? GrantedBy { get; init; }

    public bool AppliesAt(DateTimeOffset moment) =>
        (ValidFrom is null || ValidFrom <= moment) && (ValidTo is null || ValidTo > moment);
}

public static class EffectivePermissions
{
    /// <summary>A denied permission always wins, then one allowed directly, then the role's grants.</summary>
    public static IReadOnlySet<string> Resolve(
        IEnumerable<string> roleGrants,
        IEnumerable<UserPermission> exceptions,
        DateTimeOffset moment)
    {
        var applicable = exceptions.Where(exception => exception.AppliesAt(moment)).ToArray();
        var result = new HashSet<string>(roleGrants, StringComparer.OrdinalIgnoreCase);
        result.UnionWith(Codes(PermissionEffect.Allow));
        result.ExceptWith(Codes(PermissionEffect.Deny));
        return result;

        IEnumerable<string> Codes(PermissionEffect effect) =>
            applicable.Where(exception => exception.Effect == effect).Select(exception => exception.PermissionCode);
    }
}
