using HIS.Identity.Contracts;
using HIS.Security.Application.Abstractions;
using HIS.Security.Application.AccessControl.Queries;
using HIS.Security.Contracts;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Application.AccessControl.Handlers;

internal sealed class GetUserPermissionsHandler(
    ISecurityDbContext db,
    IRoleRepository roles,
    IIdentityReferenceService users,
    IUserPermissionService permissions) : IRequestHandler<GetUserPermissionsQuery, Result<UserPermissionsDto>>
{
    public async Task<Result<UserPermissionsDto>> Handle(GetUserPermissionsQuery query, CancellationToken cancellationToken)
    {
        if (await users.FindAsync(query.UserId, cancellationToken) is not { } user)
            return Result<UserPermissionsDto>.Failure(SecurityErrors.UserNotFound);

        var role = user.RoleId is { } roleId ? await roles.GetByIdAsync(roleId, cancellationToken) : null;
        var exceptions = await db.UserPermissions.AsNoTracking()
            .Where(exception => exception.UserId == user.Id)
            .OrderBy(exception => exception.PermissionCode)
            .ToListAsync(cancellationToken);
        var effective = await permissions.GetPermissionsAsync(user.Id, cancellationToken);

        return Result<UserPermissionsDto>.Success(new(
            user.Id,
            role?.Name,
            [.. exceptions.Select(exception => new UserPermissionExceptionDto(
                exception.PermissionCode, exception.Effect.ToString(), exception.ValidFrom, exception.ValidTo))],
            [.. effective.Order()]));
    }
}
