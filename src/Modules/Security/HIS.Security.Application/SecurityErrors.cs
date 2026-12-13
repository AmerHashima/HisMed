using HIS.SharedKernel;

namespace HIS.Security.Application;

public static class SecurityErrors
{
    public static Error RoleNotFound => new("Security.Role.NotFound",
        LocalizedText.Pick("Role not found", "الدور غير موجود"), ErrorType.NotFound);

    public static Error UserNotFound => new("Security.User.NotFound",
        LocalizedText.Pick("User not found", "المستخدم غير موجود"), ErrorType.NotFound);

    public static Error AdministratorIsFixed => new("Security.Role.AdministratorIsFixed",
        LocalizedText.Pick("The administrator role always holds every permission", "دور مدير النظام له كل الصلاحيات دائمًا"),
        ErrorType.Conflict);

    public static string ReservedRoleName => LocalizedText.Pick(
        "The administrator role cannot be created, renamed or deleted", "دور مدير النظام لا يمكن إنشاؤه أو إعادة تسميته أو حذفه");

    public static string RoleInUse => LocalizedText.Pick(
        "The role is assigned to users and cannot be deleted", "الدور مستخدم مع مستخدمين ولا يمكن حذفه");

    public static Error CannotGrantBeyondOwn => new("Security.Permission.CannotGrantBeyondOwn",
        LocalizedText.Pick("You can only change permissions that you hold yourself", "لا يمكنك تغيير صلاحية لا تملكها"),
        ErrorType.Forbidden);

    public static Error CannotChangeOwn => new("Security.Permission.CannotChangeOwn",
        LocalizedText.Pick("You cannot change your own permissions", "لا يمكنك تغيير صلاحياتك بنفسك"),
        ErrorType.Forbidden);

    public static Error Unknown(IEnumerable<string> codes)
    {
        var list = string.Join(", ", codes);
        return new("Security.Permission.Unknown",
            LocalizedText.Pick($"Unknown permissions: {list}", $"صلاحيات غير معروفة: {list}"), ErrorType.Validation);
    }
}
