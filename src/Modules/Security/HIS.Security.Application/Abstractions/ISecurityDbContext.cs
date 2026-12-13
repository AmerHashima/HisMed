using HIS.Security.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Application.Abstractions;

public interface ISecurityDbContext
{
    DbSet<Permission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<UserPermission> UserPermissions { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
