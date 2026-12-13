using FluentValidation;
using HIS.SharedKernel;

namespace HIS.Application.Common.Validation;

/// <summary>The rules every code-and-two-names list shares; the failing field is named by the error's key.</summary>
public static class MasterDataRules
{
    public static IRuleBuilderOptions<T, string> Code<T>(this IRuleBuilder<T, string> rule, int maximumLength = 20) => rule
        .NotEmpty()
        .WithMessage(_ => LocalizedText.Pick("Code is required.", "الكود مطلوب."))
        .MaximumLength(maximumLength)
        .WithMessage(_ => LocalizedText.Pick(
            $"Code must not exceed {maximumLength} characters.", $"الكود لا يزيد عن {maximumLength} حرف."))
        .Matches("^[A-Za-z0-9_.-]*$")
        .WithMessage(_ => LocalizedText.Pick(
            "Code can contain only English letters, digits, '-', '_' and '.'.",
            "الكود يقبل حروف إنجليزية وأرقام و - و _ و . فقط."));

    public static IRuleBuilderOptions<T, string> Name<T>(this IRuleBuilder<T, string> rule, int maximumLength = 100) => rule
        .NotEmpty()
        .WithMessage(_ => LocalizedText.Pick(
            "The name is required in Arabic and English.", "الاسم مطلوب بالعربي والإنجليزي."))
        .MaximumLength(maximumLength)
        .WithMessage(_ => LocalizedText.Pick(
            $"The name must not exceed {maximumLength} characters.", $"الاسم لا يزيد عن {maximumLength} حرف."));
}
