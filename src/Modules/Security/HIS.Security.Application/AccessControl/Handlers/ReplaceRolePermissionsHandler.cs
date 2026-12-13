using HIS.Security.Application.Abstractions;
using HIS.Security.Application.AccessControl.Commands;
using HIS.Security.Contracts;
using HIS.Security.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Application.AccessControl.Handlers;

internal sealed class ReplaceRolePermissionsHandler(
    ISecurityDbContext db,
    IRoleRepository roles,
    IUserPermissionService permissions,
    ICurrentUser currentUser) : IRequestHandler<ReplaceRolePermissionsCommand, Result>
{
    public async Task<Result> Handle(ReplaceRolePermissionsCommand command, CancellationToken cancellationToken)
    {
        if (await roles.GetByIdAsync(command.RoleId, cancellationToken) is not { } role)
            return Result.Failure(SecurityErrors.RoleNotFound);
        if (role.IsAdministrator)
            return Result.Failure(SecurityErrors.AdministratorIsFixed);

        var requested = command.Request.Permissions.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var known = await db.Permissions.AsNoTracking()
            .Where(permission => permission.IsActive)
            .Select(permission => permission.Code)
            .ToListAsync(cancellationToken);
        var unknown = requested.Except(known, StringComparer.OrdinalIgnoreCase).ToArray();
        if (unknown.Length != 0)
            return Result.Failure(SecurityErrors.Unknown(unknown));

        var current = await db.RolePermissions
            .Where(grant => grant.RoleId == role.Oid && known.Contains(grant.PermissionCode))
            .ToListAsync(cancellationToken);
        var removed = current.Where(grant => !requested.Contains(grant.PermissionCode)).ToArray();
        var added = known
            .Where(code => requested.Contains(code) && current.All(grant => grant.PermissionCode != code))
            .ToArray();

        var own = await permissions.GetPermissionsAsync(currentUser.UserId ?? Guid.Empty, cancellationToken);
        if (added.Concat(removed.Select(grant => grant.PermissionCode)).Any(code => !own.Contains(code)))
            return Result.Failure(SecurityErrors.CannotGrantBeyondOwn);

        db.RolePermissions.RemoveRange(removed);
        db.RolePermissions.AddRange(added.Select(code => new RolePermission
        {
            RoleId = role.Oid,
            PermissionCode = code,
            GrantedAt = DateTimeOffset.UtcNow,
            GrantedBy = currentUser.UserId
        }));
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
