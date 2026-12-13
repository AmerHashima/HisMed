using HIS.Identity.Contracts;
using HIS.Identity.Domain;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Identity.Infrastructure.Services;

internal sealed class IdentityReferenceService(HISDbContext context) : IIdentityReferenceService
{
    public Task<IdentityReference?> FindAsync(Guid userId, CancellationToken cancellationToken = default) =>
        context.Set<SystemUser>()
            .AsNoTracking()
            .Where(user => user.Oid == userId && !user.IsDeleted)
            .Select(user => new IdentityReference(user.Oid, user.Username, user.FullName, user.RoleId, user.IsActive))
            .SingleOrDefaultAsync(cancellationToken);

    public Task<bool> AnyInRoleAsync(Guid roleId, CancellationToken cancellationToken = default) =>
        context.Set<SystemUser>().AnyAsync(user => user.RoleId == roleId && !user.IsDeleted, cancellationToken);
}
