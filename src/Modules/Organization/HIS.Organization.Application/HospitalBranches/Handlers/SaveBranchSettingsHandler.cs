using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.HospitalBranches.Commands;
using HIS.Organization.Contracts;
using HIS.Organization.Contracts.HospitalBranches;
using HIS.Organization.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.HospitalBranches.Handlers;

internal sealed class SaveBranchSettingsHandler(
    IOrganizationDbContext db,
    IBranchReferenceService branches,
    IBranchAccessService access,
    ICurrentUser currentUser) : IRequestHandler<SaveBranchSettingsCommand, Result<BranchSettingsDto>>
{
    public async Task<Result<BranchSettingsDto>> Handle(SaveBranchSettingsCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (!await branches.ExistsAsync(command.BranchId, cancellationToken))
            return Result<BranchSettingsDto>.Failure(OrganizationErrors.BranchNotFound);
        if (!(await access.GetCurrentScopeAsync(cancellationToken)).Includes(command.BranchId))
            return Result<BranchSettingsDto>.Failure(OrganizationErrors.BranchOutsideScope);
        if (request.FacilityId is { } facilityId &&
            !await db.Facilities.AnyAsync(item => item.Id == facilityId && item.IsActive, cancellationToken))
            return Result<BranchSettingsDto>.Failure(OrganizationErrors.FacilityNotFound);

        var settings = await db.BranchSettings.SingleOrDefaultAsync(
            item => item.BranchId == command.BranchId, cancellationToken);
        if (settings is null)
        {
            settings = new BranchSettings(command.BranchId);
            db.BranchSettings.Add(settings);
        }

        settings.FacilityId = request.FacilityId;
        settings.CashPaymentTiming = Enum.Parse<PaymentTiming>(request.CashPaymentTiming, ignoreCase: true);
        settings.DischargeWithBalance = Enum.Parse<DischargeBalancePolicy>(request.DischargeWithBalance, ignoreCase: true);
        settings.UpdatedAt = DateTimeOffset.UtcNow;
        settings.UpdatedBy = currentUser.UserId;
        await db.SaveChangesAsync(cancellationToken);

        return Result<BranchSettingsDto>.Success(new(
            settings.BranchId, settings.FacilityId, settings.CashPaymentTiming.ToString(), settings.DischargeWithBalance.ToString()));
    }
}
