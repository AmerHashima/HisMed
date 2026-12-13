using HIS.Infrastructure.Common.Persistence;
using HIS.Security.Contracts;
using HIS.Security.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Infrastructure.Persistence;

/// <summary>
/// Brings the permissions table in line with <see cref="PermissionCatalog"/>. Default grants are given only when
/// a permission is first added, so what an administrator takes away later is never given back.
/// </summary>
internal sealed class PermissionSeeder(SecurityDbContext db, HISDbContext shared) : IModuleDataSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var stored = await db.Permissions.ToDictionaryAsync(
            permission => permission.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);
        var added = new List<string>();

        foreach (var definition in PermissionCatalog.All)
        {
            if (!stored.Remove(definition.Code, out var permission))
            {
                permission = new Permission { Code = definition.Code };
                db.Permissions.Add(permission);
                added.Add(definition.Code);
            }

            permission.NameAr = definition.NameAr;
            permission.NameEn = definition.NameEn;
            permission.ModuleCode = definition.ModuleCode;
            permission.IsActive = true;
        }

        // Whatever is left is no longer in the code; keep the row because grants may still point at it.
        foreach (var retired in stored.Values)
            retired.IsActive = false;

        if (added.Count != 0)
            await AddDefaultGrantsAsync(added, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task AddDefaultGrantsAsync(IReadOnlyCollection<string> added, CancellationToken cancellationToken)
    {
        var roles = await shared.Set<Role>().AsNoTracking()
            .Where(role => !role.IsDeleted)
            .Select(role => new { role.Oid, role.Name })
            .ToListAsync(cancellationToken);

        foreach (var role in roles.Where(role => !Role.IsAdministratorName(role.Name)))
        {
            db.RolePermissions.AddRange(DefaultRolePermissions.For(role.Name)
                .Intersect(added)
                .Select(code => new RolePermission
                {
                    RoleId = role.Oid,
                    PermissionCode = code,
                    GrantedAt = DateTimeOffset.UtcNow
                }));
        }
    }
}
