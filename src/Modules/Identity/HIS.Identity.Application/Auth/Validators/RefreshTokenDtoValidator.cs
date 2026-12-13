using FluentValidation;
using HIS.Identity.Contracts.Auth;
using HIS.SharedKernel;

namespace HIS.Identity.Application.Auth.Validators;

public class RefreshTokenDtoValidator : AbstractValidator<RefreshTokenDto>
{
    public RefreshTokenDtoValidator() =>
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage(_ => LocalizedText.Pick("Refresh token is required", "رمز تجديد الجلسة مطلوب"));
}
