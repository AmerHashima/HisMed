using HIS.Identity.Application.Auth.Commands;
using FluentValidation;

namespace HIS.Identity.Application.Auth.Validators;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.LoginDto)
            .NotNull()
            .WithMessage("Login data is required")
            .SetValidator(new LoginDtoValidator());
    }
}