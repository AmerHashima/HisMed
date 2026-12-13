using HIS.Security.Contracts;
using HIS.Security.Domain;
using HIS.Security.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Infrastructure.Services;

/// <summary>
/// Reads permissions from the database once per request, so a change made by an administrator
/// applies to the user's next call without signing in again.
/// </summary>
internal sealed class UserPermissionService(UserRoleReader roles, SecurityDbContext db) : IUserPermissionService
{
    private readonly Dictionary<Guid, IReadOnlySet<string>> _resolved = [];

    public async Task<IReadOnlySet<string>> GetPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (!_resolved.TryGetValue(userId, out var permissions))
            _resolved[userId] = permissions = await ResolveAsync(userId, cancellationToken);
        return permissions;
    }

    public async Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default) =>
        (await GetPermissionsAsync(userId, cancellationToken)).Contains(permission);

    public async Task<bool> CoversRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default)
    {
        if (Role.IsAdministratorName((await roles.FindAsync(userId, cancellationToken))?.RoleName))
            return true;
        if (Role.IsAdministratorName(await roles.GetRoleNameAsync(roleId, cancellationToken)))
            return false;

        return (await GetPermissionsAsync(userId, cancellationToken))
            .IsSupersetOf(await RoleGrantsAsync(roleId, cancellationToken));
    }

    private async Task<IReadOnlySet<string>> ResolveAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (await roles.FindAsync(userId, cancellationToken) is not { } role)
            return new HashSet<string>();
        if (Role.IsAdministratorName(role.RoleName))
            return PermissionCatalog.All.Select(permission => permission.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // A deleted role grants nothing.
        var grants = role is { RoleId: { } roleId, RoleName: not null }
            ? await RoleGrantsAsync(roleId, cancellationToken)
            : [];
        var exceptions = await db.UserPermissions.AsNoTracking()
            .Where(exception => exception.UserId == userId &&
                db.Permissions.Any(permission => permission.Code == exception.PermissionCode && permission.IsActive))
            .ToListAsync(cancellationToken);

        return EffectivePermissions.Resolve(grants, exceptions, DateTimeOffset.UtcNow);
    }

    private Task<List<string>> RoleGrantsAsync(Guid roleId, CancellationToken cancellationToken) =>
        db.RolePermissions.AsNoTracking()
            .Where(grant => grant.RoleId == roleId &&
                db.Permissions.Any(permission => permission.Code == grant.PermissionCode && permission.IsActive))
            .Select(grant => grant.PermissionCode)
            .ToListAsync(cancellationToken);
}
