using FluentValidation;
using HIS.Organization.Contracts.HospitalBranches;
using HIS.Organization.Domain;
using HIS.SharedKernel;

namespace HIS.Organization.Application.HospitalBranches.Validators;

public sealed class SaveBranchSettingsValidator : AbstractValidator<SaveBranchSettingsRequest>
{
    public SaveBranchSettingsValidator()
    {
        RuleFor(request => request.CashPaymentTiming)
            .Must(value => Enum.GetNames<PaymentTiming>().Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage(_ => LocalizedText.Pick(
                "Payment must be BeforeVisit or AfterVisit.", "الدفع إما قبل الكشف أو بعده."));
        RuleFor(request => request.DischargeWithBalance)
            .Must(value => Enum.GetNames<DischargeBalancePolicy>().Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage(_ => LocalizedText.Pick(
                "Discharge with a balance must be NotAllowed, WithApproval or Allowed.",
                "خروج مريض عليه مبلغ: ممنوع أو بموافقة أو مسموح."));
    }
}
