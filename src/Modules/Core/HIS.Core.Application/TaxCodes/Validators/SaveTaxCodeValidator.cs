using FluentValidation;
using HIS.Application.Common.Validation;
using HIS.Core.Contracts;
using HIS.Core.Domain;
using HIS.SharedKernel;

namespace HIS.Core.Application.TaxCodes.Validators;

public sealed class SaveTaxCodeValidator : AbstractValidator<SaveTaxCodeRequest>
{
    public SaveTaxCodeValidator()
    {
        RuleFor(request => request.CountryId)
            .NotEmpty()
            .WithMessage(_ => LocalizedText.Pick("Country is required.", "الدولة مطلوبة."));
        RuleFor(request => request.Code).Code();
        RuleFor(request => request.NameEn).Name();
        RuleFor(request => request.NameAr).Name();
        RuleFor(request => request.Treatment)
            .Must(BeKnown)
            .WithMessage(_ => LocalizedText.Pick(
                "Treatment must be Standard, ZeroRated or Exempt.", "المعاملة الضريبية: خاضع أو صفري أو معفى."));
        RuleFor(request => request.Percentage)
            .Must((request, percentage) => TaxCode.IsValidPercentage(
                Enum.Parse<TaxTreatment>(request.Treatment, ignoreCase: true), percentage))
            .WithMessage(_ => LocalizedText.Pick(
                "Standard tax needs a rate above 0; zero rated and exempt must be 0.",
                "الخاضع للضريبة نسبته أكبر من صفر، والصفري والمعفى نسبتهم صفر."))
            .When(request => BeKnown(request.Treatment));
        RuleFor(request => request.ExemptionReasonCode)
            .MaximumLength(50)
            .WithMessage(_ => LocalizedText.Pick(
                "Exemption reason must not exceed 50 characters.", "كود سبب الإعفاء لا يزيد عن 50 حرف."));
    }

    private static bool BeKnown(string? treatment) =>
        Enum.GetNames<TaxTreatment>().Contains(treatment, StringComparer.OrdinalIgnoreCase);
}
