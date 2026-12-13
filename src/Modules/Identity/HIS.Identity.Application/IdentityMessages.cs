using HIS.SharedKernel;

namespace HIS.Identity.Application;

internal static class IdentityMessages
{
    public static string InvalidCredentials => LocalizedText.Pick(
        "Invalid username or password.", "اسم المستخدم أو كلمة المرور غير صحيحة.");

    public static string AccountLocked => LocalizedText.Pick(
        "Too many failed attempts. Try again in a few minutes or contact the administrator.",
        "محاولات دخول خاطئة كثيرة. حاول بعد دقائق أو تواصل مع مدير النظام.");

    public static string SessionEnded => LocalizedText.Pick(
        "Your session has ended. Please sign in again.", "انتهت الجلسة. سجّل الدخول مرة أخرى.");

    public static string RegistrationClosed => LocalizedText.Pick(
        "Accounts are created by the administrator.", "الحسابات ينشئها مدير النظام.");

    public static string RoleAboveOwn => LocalizedText.Pick(
        "This role has permissions that you do not have.", "هذا الدور له صلاحيات لا تملكها.");

    public static string RoleNotFound => LocalizedText.Pick("Role not found.", "الدور غير موجود.");

    public static string UsernameTaken => LocalizedText.Pick(
        "This username is already in use.", "اسم المستخدم مستخدم بالفعل.");

    public static string EmailTaken => LocalizedText.Pick(
        "This email is already in use.", "البريد الإلكتروني مستخدم بالفعل.");

    public static string CannotDisableOwnAccount => LocalizedText.Pick(
        "You cannot deactivate, delete or change the role of your own account.",
        "لا يمكنك إيقاف حسابك أو حذفه أو تغيير دوره بنفسك.");

    public static string CurrentPasswordWrong => LocalizedText.Pick(
        "The current password is not correct.", "كلمة المرور الحالية غير صحيحة.");

    public static string UserNotFound => LocalizedText.Pick("User not found.", "المستخدم غير موجود.");
}
