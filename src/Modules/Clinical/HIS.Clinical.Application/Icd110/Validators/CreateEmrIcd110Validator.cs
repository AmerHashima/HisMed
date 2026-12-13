using HIS.Clinical.Application.Icd110.Commands;
using FluentValidation;

namespace HIS.Clinical.Application.Icd110.Validators
{
    // The int fields are flags/codes where 0 is a valid value, so they use
    // GreaterThanOrEqualTo(0) instead of NotEmpty() (NotEmpty rejects 0 for ints).
    public sealed class CreateEmrIcd110Validator : AbstractValidator<CreateEmrIcd110Command>
    {
        public CreateEmrIcd110Validator()
        {
            RuleFor(x => x.Emr.CodeId)
                .NotEmpty()
                .WithMessage("CodeId is required");

            RuleFor(x => x.Emr.AsciidDesc)
                .NotEmpty()
                .WithMessage("AsciidDesc is required");

            RuleFor(x => x.Emr.AsciiShortDesc)
                .NotEmpty()
                .WithMessage("AsciiShortDesc is required");

            RuleFor(x => x.Emr.Effectivefrom)
                .NotEmpty()
                .WithMessage("Effectivefrom is required");

            RuleFor(x => x.Emr.Level).GreaterThanOrEqualTo(0).WithMessage("Level must be 0 or greater");
            RuleFor(x => x.Emr.Dagger).GreaterThanOrEqualTo(0).WithMessage("Dagger must be 0 or greater");
            RuleFor(x => x.Emr.Asterisk).GreaterThanOrEqualTo(0).WithMessage("Asterisk must be 0 or greater");
            RuleFor(x => x.Emr.Valid).GreaterThanOrEqualTo(0).WithMessage("Valid must be 0 or greater");
            RuleFor(x => x.Emr.AustCode).GreaterThanOrEqualTo(0).WithMessage("AustCode must be 0 or greater");
            RuleFor(x => x.Emr.Rdiag).GreaterThanOrEqualTo(0).WithMessage("Rdiag must be 0 or greater");
            RuleFor(x => x.Emr.MorphCode).GreaterThanOrEqualTo(0).WithMessage("MorphCode must be 0 or greater");
            RuleFor(x => x.Emr.UnacceptPdx).GreaterThanOrEqualTo(0).WithMessage("UnacceptPdx must be 0 or greater");

            RuleFor(x => x.Emr.Sex)
                .InclusiveBetween(1, 2)
                .WithMessage("Sex must be 1 (Male) or 2 (Female)")
                .When(x => x.Emr.Sex.HasValue);

            // DiagnosisId is optional: the column is nullable (migration MakeDignosisFkNullale),
            // so an ICD code can exist in the catalog without being linked to a diagnosis.
        }
    }
}
