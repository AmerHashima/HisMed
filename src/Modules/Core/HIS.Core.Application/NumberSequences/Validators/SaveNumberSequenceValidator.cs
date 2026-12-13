using FluentValidation;
using HIS.Core.Contracts;
using HIS.SharedKernel;

namespace HIS.Core.Application.NumberSequences.Validators;

public sealed class SaveNumberSequenceValidator : AbstractValidator<SaveNumberSequenceRequest>
{
    public SaveNumberSequenceValidator()
    {
        RuleFor(request => request.DocumentType)
            .Must(type => DocumentTypes.All.Contains(type))
            .WithMessage(_ => LocalizedText.Pick("Unknown document type.", "نوع المستند غير معروف."));
        RuleFor(request => request.Prefix)
            .NotNull()
            .Matches("^[A-Za-z0-9/-]{0,10}$")
            .WithMessage(_ => LocalizedText.Pick(
                "Prefix can have up to 10 English letters, digits, '-' or '/'.",
                "البادئة حتى 10 حروف إنجليزية أو أرقام أو - أو /."));
        RuleFor(request => request.NextNumber)
            .GreaterThan(0)
            .WithMessage(_ => LocalizedText.Pick("The next number must be above 0.", "الرقم التالي أكبر من صفر."));
        RuleFor(request => request.Padding)
            .LessThanOrEqualTo((byte)12)
            .WithMessage(_ => LocalizedText.Pick("The number of digits must be 0 to 12.", "عدد الخانات من 0 إلى 12."));
    }
}
