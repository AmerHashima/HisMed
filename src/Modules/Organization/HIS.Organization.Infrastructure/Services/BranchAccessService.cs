using HIS.Infrastructure.Common.Persistence;
using HIS.Organization.Contracts;
using HIS.Organization.Domain;
using HIS.Organization.Infrastructure.Persistence;
using HIS.Security.Contracts;
using HIS.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Infrastructure.Services;

/// <summary>Reads the assignments on every request, so a change applies to the user's next call.</summary>
internal sealed class BranchAccessService(
    OrganizationDbContext db,
    HISDbContext shared,
    IUserPermissionService permissions,
    ICurrentUser currentUser) : IBranchAccessService, IBranchReferenceService
{
    public Task<bool> ExistsAsync(Guid branchId, CancellationToken cancellationToken = default) =>
        shared.Set<HospitalBranch>().AnyAsync(branch => branch.Oid == branchId && !branch.IsDeleted, cancellationToken);

    public async Task<BranchScope> GetScopeAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (await permissions.HasPermissionAsync(userId, Permissions.BranchesAccessAll, cancellationToken))
            return new BranchScope(true, []);

        return new BranchScope(false, await db.UserBranches.AsNoTracking()
            .Where(item => item.UserId == userId)
            .Select(item => item.BranchId)
            .ToListAsync(cancellationToken));
    }

    public Task<BranchScope> GetCurrentScopeAsync(CancellationToken cancellationToken = default) =>
        currentUser.UserId is { } userId
            ? GetScopeAsync(userId, cancellationToken)
            : Task.FromResult(new BranchScope(false, []));
}
