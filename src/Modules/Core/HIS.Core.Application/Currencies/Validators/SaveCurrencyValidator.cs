using FluentValidation;
using HIS.Application.Common.Validation;
using HIS.Core.Contracts;
using HIS.SharedKernel;

namespace HIS.Core.Application.Currencies.Validators;

public sealed class SaveCurrencyValidator : AbstractValidator<SaveCurrencyRequest>
{
    public SaveCurrencyValidator()
    {
        RuleFor(request => request.Code).Code();
        RuleFor(request => request.NameEn).Name();
        RuleFor(request => request.NameAr).Name();
        RuleFor(request => request.Symbol)
            .MaximumLength(10)
            .WithMessage(_ => LocalizedText.Pick("Symbol must not exceed 10 characters.", "الرمز لا يزيد عن 10 أحرف."));
        RuleFor(request => request.DecimalPlaces)
            .LessThanOrEqualTo((byte)4)
            .WithMessage(_ => LocalizedText.Pick("Decimal places must be 0 to 4.", "عدد الكسور من 0 إلى 4."));
    }
}
