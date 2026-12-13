using FluentValidation;
using HIS.Security.Contracts;
using HIS.SharedKernel;

namespace HIS.Security.Application.AccessControl.Validators;

public sealed class ReplaceRolePermissionsValidator : AbstractValidator<ReplaceRolePermissionsRequest>
{
    public ReplaceRolePermissionsValidator() =>
        RuleFor(request => request.Permissions)
            .NotNull()
            .WithMessage(_ => LocalizedText.Pick("Permissions are required", "قائمة الصلاحيات مطلوبة"));
}
