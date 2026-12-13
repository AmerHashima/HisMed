using System.Linq.Expressions;
using FluentValidation;
using HIS.Application.Common.Validation;
using HIS.Organization.Contracts.Facilities;
using HIS.Organization.Domain;
using HIS.SharedKernel;

namespace HIS.Organization.Application.Facilities.Validators;

public sealed class SaveFacilityValidator : AbstractValidator<SaveFacilityRequest>
{
    public SaveFacilityValidator()
    {
        RuleFor(request => request.Code).Code();
        RuleFor(request => request.NameEn).Name(200);
        RuleFor(request => request.NameAr).Name(200);
        RuleFor(request => request.CountryCode).Code();
        RuleFor(request => request.CurrencyCode).Code();

        RuleFor(request => request.TaxNumber)
            .Must((request, taxNumber) => Facility.IsValidTaxNumber(request.CountryCode, taxNumber!))
            .WithMessage(_ => LocalizedText.Pick(
                "The tax number is not valid: 9 digits in Egypt; 15 digits starting and ending with 3 in Saudi Arabia.",
                "الرقم الضريبي غير صحيح: 9 أرقام في مصر، و15 رقم يبدأ وينتهي بـ3 في السعودية."))
            .When(request => !string.IsNullOrEmpty(request.TaxNumber) && !string.IsNullOrEmpty(request.CountryCode));

        LimitLength(request => request.CommercialRegistrationNumber);
        LimitLength(request => request.TaxNumber);
        LimitLength(request => request.HealthLicenseNumber);

        RuleFor(request => request.TimeZoneId)
            .Must(id => !string.IsNullOrEmpty(id) && TimeZoneInfo.TryFindSystemTimeZoneById(id, out _))
            .WithMessage(_ => LocalizedText.Pick("Unknown time zone.", "المنطقة الزمنية غير معروفة."));
    }

    private void LimitLength(Expression<Func<SaveFacilityRequest, string?>> property) =>
        RuleFor(property)
            .MaximumLength(50)
            .WithMessage(_ => LocalizedText.Pick("Must not exceed 50 characters.", "لا يزيد عن 50 حرف."));
}
