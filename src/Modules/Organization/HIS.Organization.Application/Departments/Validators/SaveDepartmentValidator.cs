using FluentValidation;
using HIS.Application.Common.Validation;
using HIS.Organization.Contracts.Departments;
using HIS.Organization.Domain;
using HIS.SharedKernel;

namespace HIS.Organization.Application.Departments.Validators;

public sealed class SaveDepartmentValidator : AbstractValidator<SaveDepartmentRequest>
{
    public SaveDepartmentValidator()
    {
        RuleFor(request => request.BranchId)
            .NotEmpty()
            .WithMessage(_ => LocalizedText.Pick("Branch is required.", "الفرع مطلوب."));
        RuleFor(request => request.Code).Code();
        RuleFor(request => request.NameEn).Name();
        RuleFor(request => request.NameAr).Name();
        RuleFor(request => request.Kind)
            .Must(kind => Enum.GetNames<DepartmentKind>().Contains(kind, StringComparer.OrdinalIgnoreCase))
            .WithMessage(_ => LocalizedText.Pick("Unknown department kind.", "نوع القسم غير معروف."));
    }
}
