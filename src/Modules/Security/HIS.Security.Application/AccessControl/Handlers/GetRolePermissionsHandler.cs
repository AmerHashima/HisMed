using HIS.Security.Application.Abstractions;
using HIS.Security.Application.AccessControl.Queries;
using HIS.Security.Contracts;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Application.AccessControl.Handlers;

internal sealed class GetRolePermissionsHandler(ISecurityDbContext db, IRoleRepository roles)
    : IRequestHandler<GetRolePermissionsQuery, Result<RolePermissionsDto>>
{
    public async Task<Result<RolePermissionsDto>> Handle(GetRolePermissionsQuery query, CancellationToken cancellationToken)
    {
        if (await roles.GetByIdAsync(query.RoleId, cancellationToken) is not { } role)
            return Result<RolePermissionsDto>.Failure(SecurityErrors.RoleNotFound);

        var codes = role.IsAdministrator
            ? PermissionCatalog.All.Select(permission => permission.Code).ToList()
            : await db.RolePermissions.AsNoTracking()
                .Where(grant => grant.RoleId == role.Oid)
                .Join(db.Permissions.Where(permission => permission.IsActive),
                    grant => grant.PermissionCode, permission => permission.Code, (_, permission) => permission.Code)
                .OrderBy(code => code)
                .ToListAsync(cancellationToken);

        return Result<RolePermissionsDto>.Success(new(role.Oid, role.Name, role.IsAdministrator, codes));
    }
}
