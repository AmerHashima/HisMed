using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.HospitalBranches.Queries;
using HIS.Organization.Contracts;
using HIS.Organization.Contracts.HospitalBranches;
using HIS.Organization.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.HospitalBranches.Handlers;

internal sealed class GetBranchSettingsHandler(IOrganizationDbContext db, IBranchReferenceService branches)
    : IRequestHandler<GetBranchSettingsQuery, Result<BranchSettingsDto>>
{
    public async Task<Result<BranchSettingsDto>> Handle(GetBranchSettingsQuery query, CancellationToken cancellationToken)
    {
        if (!await branches.ExistsAsync(query.BranchId, cancellationToken))
            return Result<BranchSettingsDto>.Failure(OrganizationErrors.BranchNotFound);

        var settings = await db.BranchSettings.AsNoTracking()
            .SingleOrDefaultAsync(item => item.BranchId == query.BranchId, cancellationToken)
            ?? new BranchSettings(query.BranchId);
        return Result<BranchSettingsDto>.Success(new(
            settings.BranchId, settings.FacilityId, settings.CashPaymentTiming.ToString(), settings.DischargeWithBalance.ToString()));
    }
}
