using HIS.Identity.Contracts;
using HIS.Security.Application.Abstractions;
using HIS.Security.Application.AccessControl.Commands;
using HIS.Security.Contracts;
using HIS.Security.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Application.AccessControl.Handlers;

internal sealed class ReplaceUserPermissionsHandler(
    ISecurityDbContext db,
    IRoleRepository roles,
    IIdentityReferenceService users,
    IUserPermissionService permissions,
    ICurrentUser currentUser) : IRequestHandler<ReplaceUserPermissionsCommand, Result>
{
    public async Task<Result> Handle(ReplaceUserPermissionsCommand command, CancellationToken cancellationToken)
    {
        if (command.UserId == currentUser.UserId)
            return Result.Failure(SecurityErrors.CannotChangeOwn);
        if (await users.FindAsync(command.UserId, cancellationToken) is not { } user)
            return Result.Failure(SecurityErrors.UserNotFound);
        if (user.RoleId is { } roleId && await roles.GetByIdAsync(roleId, cancellationToken) is { IsAdministrator: true })
            return Result.Failure(SecurityErrors.AdministratorIsFixed);

        var known = await db.Permissions.AsNoTracking()
            .Where(permission => permission.IsActive)
            .ToDictionaryAsync(permission => permission.Code, permission => permission.Code,
                StringComparer.OrdinalIgnoreCase, cancellationToken);
        var unknown = command.Request.Exceptions
            .Select(exception => exception.PermissionCode)
            .Where(code => !known.ContainsKey(code))
            .ToArray();
        if (unknown.Length != 0)
            return Result.Failure(SecurityErrors.Unknown(unknown));

        var current = await db.UserPermissions
            .Where(exception => exception.UserId == user.Id)
            .ToListAsync(cancellationToken);
        var requested = command.Request.Exceptions.Select(exception => new UserPermission
        {
            UserId = user.Id,
            PermissionCode = known[exception.PermissionCode],
            Effect = Enum.Parse<PermissionEffect>(exception.Effect, ignoreCase: true),
            ValidFrom = exception.ValidFrom,
            ValidTo = exception.ValidTo,
            GrantedAt = DateTimeOffset.UtcNow,
            GrantedBy = currentUser.UserId
        }).ToArray();

        var removed = current.Where(existing => !requested.Any(item => Same(item, existing))).ToArray();
        var added = requested.Where(item => !current.Any(existing => Same(item, existing))).ToArray();

        var own = await permissions.GetPermissionsAsync(currentUser.UserId ?? Guid.Empty, cancellationToken);
        if (added.Concat(removed).Any(item => !own.Contains(item.PermissionCode)))
            return Result.Failure(SecurityErrors.CannotGrantBeyondOwn);

        // A changed exception has the same key as the old one, so it is updated in place.
        foreach (var existing in removed)
        {
            if (added.FirstOrDefault(item => item.PermissionCode == existing.PermissionCode) is { } replacement)
                db.UserPermissions.Entry(existing).CurrentValues.SetValues(replacement);
            else
                db.UserPermissions.Remove(existing);
        }
        db.UserPermissions.AddRange(added.Where(item => removed.All(existing => existing.PermissionCode != item.PermissionCode)));
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static bool Same(UserPermission left, UserPermission right) =>
        left.PermissionCode == right.PermissionCode &&
        left.Effect == right.Effect &&
        left.ValidFrom == right.ValidFrom &&
        left.ValidTo == right.ValidTo;
}
