using HIS.Identity.Application.Auth.Commands;
using FluentValidation;

namespace HIS.Identity.Application.Auth.Validators;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.RegisterDto)
            .NotNull()
            .WithMessage("Registration data is required")
            .SetValidator(new RegisterDtoValidator());
    }
}