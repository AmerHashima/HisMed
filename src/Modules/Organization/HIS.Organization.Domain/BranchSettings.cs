namespace HIS.Organization.Domain;

public enum PaymentTiming
{
    BeforeVisit = 1,
    AfterVisit = 2
}

public enum DischargeBalancePolicy
{
    NotAllowed = 1,

    /// <summary>A manager approves and the patient signs an undertaking to pay.</summary>
    WithApproval = 2,
    Allowed = 3
}

/// <summary>How one branch works. A branch without a saved row uses these defaults.</summary>
public sealed class BranchSettings(Guid branchId)
{
    public Guid BranchId { get; private set; } = branchId;

    /// <summary>The legal entity that issues the branch's invoices.</summary>
    public Guid? FacilityId { get; set; }

    /// <summary>When a patient who pays cash pays for an outpatient visit.</summary>
    public PaymentTiming CashPaymentTiming { get; set; } = PaymentTiming.BeforeVisit;

    /// <summary>Whether an inpatient can leave while still owing money.</summary>
    public DischargeBalancePolicy DischargeWithBalance { get; set; } = DischargeBalancePolicy.WithApproval;
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
}
