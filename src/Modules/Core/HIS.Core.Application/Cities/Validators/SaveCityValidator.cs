using FluentValidation;
using HIS.Application.Common.Validation;
using HIS.Core.Contracts;
using HIS.SharedKernel;

namespace HIS.Core.Application.Cities.Validators;

public sealed class SaveCityValidator : AbstractValidator<SaveCityRequest>
{
    public SaveCityValidator()
    {
        RuleFor(request => request.CountryId)
            .NotEmpty()
            .WithMessage(_ => LocalizedText.Pick("Country is required.", "الدولة مطلوبة."));
        RuleFor(request => request.Code).Code();
        RuleFor(request => request.NameEn).Name();
        RuleFor(request => request.NameAr).Name();
    }
}
