using HIS.Identity.Contracts;
using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.UserBranches.Queries;
using HIS.Organization.Contracts;
using HIS.Organization.Contracts.UserBranches;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.UserBranches.Handlers;

internal sealed class GetUserBranchesHandler(
    IOrganizationDbContext db,
    IHospitalBranchRepository branches,
    IIdentityReferenceService users,
    IBranchAccessService access) : IRequestHandler<GetUserBranchesQuery, Result<UserBranchesDto>>
{
    public async Task<Result<UserBranchesDto>> Handle(GetUserBranchesQuery query, CancellationToken cancellationToken)
    {
        if (await users.FindAsync(query.UserId, cancellationToken) is null)
            return Result<UserBranchesDto>.Failure(OrganizationErrors.UserNotFound);

        var scope = await access.GetScopeAsync(query.UserId, cancellationToken);
        var defaultBranchId = await db.UserBranches.AsNoTracking()
            .Where(item => item.UserId == query.UserId && item.IsDefault)
            .OrderBy(item => item.BranchId)
            .Select(item => (Guid?)item.BranchId)
            .FirstOrDefaultAsync(cancellationToken);

        return Result<UserBranchesDto>.Success(new(
            query.UserId,
            scope.All,
            [.. (await branches.GetActiveBranchesAsync(cancellationToken))
                .Where(branch => scope.Includes(branch.Oid))
                .Select(branch => new UserBranchDto(
                    branch.Oid, branch.Code, branch.Name, branch.NameAr, branch.Oid == defaultBranchId))]));
    }
}
