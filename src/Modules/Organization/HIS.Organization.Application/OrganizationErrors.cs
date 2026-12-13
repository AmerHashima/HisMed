using HIS.SharedKernel;

namespace HIS.Organization.Application;

internal static class OrganizationErrors
{
    public static Error FacilityNotFound => new("Organization.Facility.NotFound",
        LocalizedText.Pick("The facility was not found", "المنشأة غير موجودة"), ErrorType.NotFound);

    public static Error BranchNotFound => new("Organization.Branch.NotFound",
        LocalizedText.Pick("The branch was not found", "الفرع غير موجود"), ErrorType.NotFound);

    public static Error DepartmentNotFound => new("Organization.Department.NotFound",
        LocalizedText.Pick("The department was not found", "القسم غير موجود"), ErrorType.NotFound);

    public static Error UserNotFound => new("Organization.User.NotFound",
        LocalizedText.Pick("The user was not found", "المستخدم غير موجود"), ErrorType.NotFound);

    public static Error CodeInUse => new("Organization.CodeInUse",
        LocalizedText.Pick("This code is already in use", "الكود مستخدم بالفعل"), ErrorType.Conflict);

    public static Error UnknownCountry => new("Organization.Facility.UnknownCountry",
        LocalizedText.Pick("The country is unknown or inactive", "الدولة غير معروفة أو موقوفة"), ErrorType.Validation);

    public static Error UnknownCurrency => new("Organization.Facility.UnknownCurrency",
        LocalizedText.Pick("The currency is unknown or inactive", "العملة غير معروفة أو موقوفة"), ErrorType.Validation);

    public static Error FacilityInUse => new("Organization.Facility.InUse",
        LocalizedText.Pick("Branches still invoice under this facility", "لا يمكن إيقاف منشأة تصدر فواتير فروع"), ErrorType.Conflict);

    public static Error DepartmentBranchIsFixed => new("Organization.Department.BranchIsFixed",
        LocalizedText.Pick("A department cannot move to another branch", "لا يمكن نقل القسم إلى فرع آخر"), ErrorType.Conflict);

    public static Error InvalidParent => new("Organization.Department.InvalidParent",
        LocalizedText.Pick(
            "The parent must be another department of the same branch and not one under this department",
            "القسم الرئيسي يجب أن يكون من نفس الفرع وليس تابعًا لهذا القسم"), ErrorType.Validation);

    public static Error BranchOutsideScope => new("Organization.Branch.OutsideScope",
        LocalizedText.Pick("You do not work in this branch", "هذا الفرع خارج الفروع المسموحة لك"), ErrorType.Forbidden);

    public static Error CannotChangeOwnBranches => new("Organization.UserBranches.CannotChangeOwn",
        LocalizedText.Pick("You cannot change your own branches", "لا يمكنك تغيير فروعك بنفسك"), ErrorType.Forbidden);
}
