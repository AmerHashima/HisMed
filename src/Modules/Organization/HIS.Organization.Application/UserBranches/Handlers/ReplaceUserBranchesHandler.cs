using HIS.Identity.Contracts;
using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.UserBranches.Commands;
using HIS.Organization.Contracts;
using HIS.Organization.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.UserBranches.Handlers;

internal sealed class ReplaceUserBranchesHandler(
    IOrganizationDbContext db,
    IHospitalBranchRepository branches,
    IIdentityReferenceService users,
    IBranchAccessService access,
    ICurrentUser currentUser) : IRequestHandler<ReplaceUserBranchesCommand, Result>
{
    public async Task<Result> Handle(ReplaceUserBranchesCommand command, CancellationToken cancellationToken)
    {
        if (command.UserId == currentUser.UserId)
            return Result.Failure(OrganizationErrors.CannotChangeOwnBranches);
        if (await users.FindAsync(command.UserId, cancellationToken) is null)
            return Result.Failure(OrganizationErrors.UserNotFound);

        var requested = command.Request.BranchIds.ToHashSet();
        var active = (await branches.GetActiveBranchesAsync(cancellationToken)).Select(branch => branch.Oid).ToHashSet();
        if (!requested.IsSubsetOf(active))
            return Result.Failure(OrganizationErrors.BranchNotFound);

        // Someone who manages one branch can neither give out nor take away the others.
        var current = await db.UserBranches.Where(item => item.UserId == command.UserId).ToListAsync(cancellationToken);
        var scope = await access.GetCurrentScopeAsync(cancellationToken);
        var changed = current.Select(item => item.BranchId).Where(active.Contains).ToHashSet();
        changed.SymmetricExceptWith(requested);
        if (changed.Any(branchId => !scope.Includes(branchId)))
            return Result.Failure(OrganizationErrors.BranchOutsideScope);

        foreach (var item in current)
        {
            if (requested.Remove(item.BranchId))
                item.IsDefault = item.BranchId == command.Request.DefaultBranchId;
            else
                db.UserBranches.Remove(item);
        }

        db.UserBranches.AddRange(requested.Select(branchId => new UserBranch
        {
            UserId = command.UserId,
            BranchId = branchId,
            IsDefault = branchId == command.Request.DefaultBranchId,
            AssignedAt = DateTimeOffset.UtcNow,
            AssignedBy = currentUser.UserId
        }));
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
