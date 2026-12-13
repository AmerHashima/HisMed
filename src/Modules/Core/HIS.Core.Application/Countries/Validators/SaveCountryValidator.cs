using FluentValidation;
using HIS.Application.Common.Validation;
using HIS.Core.Contracts;

namespace HIS.Core.Application.Countries.Validators;

public sealed class SaveCountryValidator : AbstractValidator<SaveCountryRequest>
{
    public SaveCountryValidator()
    {
        RuleFor(request => request.Code).Code();
        RuleFor(request => request.NameEn).Name();
        RuleFor(request => request.NameAr).Name();
    }
}
