namespace HIS.Organization.Contracts.HospitalBranches;

/// <param name="FacilityId">The legal entity that issues the branch's invoices.</param>
/// <param name="CashPaymentTiming">BeforeVisit or AfterVisit.</param>
/// <param name="DischargeWithBalance">NotAllowed, WithApproval or Allowed.</param>
public sealed record BranchSettingsDto(
    Guid BranchId, Guid? FacilityId, string CashPaymentTiming, string DischargeWithBalance);

public sealed record SaveBranchSettingsRequest(
    Guid? FacilityId, string CashPaymentTiming, string DischargeWithBalance);
