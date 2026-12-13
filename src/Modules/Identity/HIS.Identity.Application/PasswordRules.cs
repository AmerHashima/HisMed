using FluentValidation;
using HIS.SharedKernel;

namespace HIS.Identity.Application;

internal static class PasswordRules
{
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty()
        .WithMessage(_ => LocalizedText.Pick("Password is required.", "كلمة المرور مطلوبة."))
        .MaximumLength(100)
        .WithMessage(_ => LocalizedText.Pick(
            "Password must not exceed 100 characters.", "كلمة المرور لا تزيد عن 100 حرف."))
        .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$")
        .WithMessage(_ => LocalizedText.Pick(
            "Password must have at least 8 characters with a lowercase letter, an uppercase letter, a digit and a special character.",
            "كلمة المرور 8 أحرف على الأقل، وفيها حرف صغير وحرف كبير ورقم ورمز."));
}
