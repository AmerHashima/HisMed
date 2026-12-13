using HIS.Application.Common.Exceptions;
using HIS.Identity.Application.Abstractions;
using HIS.Security.Contracts;
using HIS.SharedKernel;

namespace HIS.Identity.Application;

public sealed class UserAccountGuard(
    ICurrentUser currentUser,
    IRoleReferenceService roles,
    IUserPermissionService permissions) : IUserAccountGuard
{
    public async Task EnsureCanManageRoleAsync(Guid? roleId, CancellationToken cancellationToken = default)
    {
        // Nobody depends on a missing or deleted role, so anyone who manages users may move people off it.
        if (roleId is not { } id || !await roles.ExistsAsync(id, cancellationToken))
            return;

        if (currentUser.UserId is not { } actor || !await permissions.CoversRoleAsync(actor, id, cancellationToken))
            throw new ForbiddenException(IdentityMessages.RoleAboveOwn);
    }

    public bool IsCurrentUser(Guid userId) => currentUser.UserId == userId;
}
