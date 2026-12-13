using FluentValidation;
using HIS.Identity.Contracts.Auth;
using HIS.SharedKernel;

namespace HIS.Identity.Application.Auth.Validators;

public sealed class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(request => request.CurrentPassword)
            .NotEmpty()
            .WithMessage(_ => LocalizedText.Pick("Current password is required.", "كلمة المرور الحالية مطلوبة."));
        RuleFor(request => request.NewPassword).StrongPassword();
        RuleFor(request => request.NewPassword)
            .NotEqual(request => request.CurrentPassword)
            .WithMessage(_ => LocalizedText.Pick(
                "The new password must be different from the current one.", "كلمة المرور الجديدة يجب أن تختلف عن الحالية."));
    }
}

public sealed class ResetPasswordDtoValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordDtoValidator() => RuleFor(request => request.NewPassword).StrongPassword();
}
