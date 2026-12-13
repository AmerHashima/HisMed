using FluentValidation;
using HIS.Security.Contracts;
using HIS.Security.Domain;
using HIS.SharedKernel;

namespace HIS.Security.Application.AccessControl.Validators;

public sealed class ReplaceUserPermissionsValidator : AbstractValidator<ReplaceUserPermissionsRequest>
{
    public ReplaceUserPermissionsValidator()
    {
        RuleFor(request => request.Exceptions)
            .NotNull()
            .WithMessage(_ => LocalizedText.Pick("Exceptions are required", "قائمة الاستثناءات مطلوبة"));

        RuleFor(request => request.Exceptions)
            .Must(exceptions => exceptions
                .GroupBy(exception => exception.PermissionCode, StringComparer.OrdinalIgnoreCase)
                .All(group => group.Count() == 1))
            .WithMessage(_ => LocalizedText.Pick("Each permission can appear once", "لا يمكن تكرار نفس الصلاحية"))
            .When(request => request.Exceptions is not null);

        RuleForEach(request => request.Exceptions).ChildRules(exception =>
        {
            exception.RuleFor(item => item.PermissionCode)
                .NotEmpty()
                .WithMessage(_ => LocalizedText.Pick("Permission is required", "الصلاحية مطلوبة"));
            exception.RuleFor(item => item.Effect)
                .Must(effect => Enum.GetNames<PermissionEffect>().Contains(effect, StringComparer.OrdinalIgnoreCase))
                .WithMessage(_ => LocalizedText.Pick("Effect must be Allow or Deny", "النوع يجب أن يكون سماح أو منع"));
            exception.RuleFor(item => item.ValidTo)
                .GreaterThan(item => item.ValidFrom)
                .WithMessage(_ => LocalizedText.Pick("The end must be after the start", "تاريخ النهاية يجب أن يكون بعد البداية"))
                .When(item => item.ValidFrom.HasValue && item.ValidTo.HasValue);
        });
    }
}
