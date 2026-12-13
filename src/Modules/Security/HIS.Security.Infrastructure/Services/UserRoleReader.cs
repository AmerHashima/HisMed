using HIS.Identity.Contracts;
using HIS.Infrastructure.Common.Persistence;
using HIS.Security.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Infrastructure.Services;

internal sealed record UserRole(Guid? RoleId, string? RoleName);

/// <summary>Resolves the role of an active user. Identity owns the user, Security owns the role.</summary>
internal sealed class UserRoleReader(IIdentityReferenceService identities, HISDbContext context)
{
    /// <returns>Null when the user does not exist or is inactive.</returns>
    public async Task<UserRole?> FindAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (await identities.FindAsync(userId, cancellationToken) is not { IsActive: true } user)
            return null;

        return new UserRole(
            user.RoleId,
            user.RoleId is { } roleId ? await GetRoleNameAsync(roleId, cancellationToken) : null);
    }

    /// <returns>Null when the role does not exist or was deleted.</returns>
    public Task<string?> GetRoleNameAsync(Guid roleId, CancellationToken cancellationToken) =>
        context.Set<Role>()
            .AsNoTracking()
            .Where(role => role.Oid == roleId && !role.IsDeleted)
            .Select(role => (string?)role.Name)
            .SingleOrDefaultAsync(cancellationToken);
}
