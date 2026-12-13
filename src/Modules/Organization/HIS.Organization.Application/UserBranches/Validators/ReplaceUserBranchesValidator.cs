using FluentValidation;
using HIS.Organization.Contracts.UserBranches;
using HIS.SharedKernel;

namespace HIS.Organization.Application.UserBranches.Validators;

public sealed class ReplaceUserBranchesValidator : AbstractValidator<ReplaceUserBranchesRequest>
{
    public ReplaceUserBranchesValidator()
    {
        RuleFor(request => request.BranchIds)
            .NotNull()
            .WithMessage(_ => LocalizedText.Pick("Branches are required.", "قائمة الفروع مطلوبة."));
        RuleFor(request => request.DefaultBranchId)
            .Must((request, id) => request.BranchIds.Contains(id!.Value))
            .WithMessage(_ => LocalizedText.Pick(
                "The default branch must be one of the user's branches.", "الفرع الافتراضي يجب أن يكون من فروع المستخدم."))
            .When(request => request.BranchIds is not null && request.DefaultBranchId is not null);
    }
}
