namespace HIS.Security.Contracts;

/// <summary>Permission codes. Each one is also the name of the authorization policy that requires it.</summary>
public static class Permissions
{
    public const string UsersView = "Identity.Users.View";
    public const string UsersCreate = "Identity.Users.Create";
    public const string UsersUpdate = "Identity.Users.Update";
    public const string UsersDelete = "Identity.Users.Delete";
    public const string UsersResetPassword = "Identity.Users.ResetPassword";
    public const string UsersManageSessions = "Identity.Users.ManageSessions";

    public const string RolesView = "Security.Roles.View";
    public const string RolesCreate = "Security.Roles.Create";
    public const string RolesUpdate = "Security.Roles.Update";
    public const string RolesDelete = "Security.Roles.Delete";
    public const string RolesAssignPermissions = "Security.Roles.AssignPermissions";
    public const string UserPermissionsManage = "Security.UserPermissions.Manage";

    public const string GeographyView = "Core.Geography.View";
    public const string GeographyManage = "Core.Geography.Manage";
    public const string CurrenciesView = "Core.Currencies.View";
    public const string CurrenciesManage = "Core.Currencies.Manage";
    public const string TaxCodesView = "Core.TaxCodes.View";
    public const string TaxCodesManage = "Core.TaxCodes.Manage";
    public const string NumberSequencesView = "Core.NumberSequences.View";
    public const string NumberSequencesManage = "Core.NumberSequences.Manage";

    public const string LookupsView = "ReferenceData.Lookups.View";
    public const string LookupsManage = "ReferenceData.Lookups.Manage";

    public const string FacilitiesView = "Organization.Facilities.View";
    public const string FacilitiesManage = "Organization.Facilities.Manage";
    public const string BranchesView = "Organization.Branches.View";
    public const string BranchesManage = "Organization.Branches.Manage";
    /// <summary>Work in every branch. Without it a user works only in the branches assigned to them.</summary>
    public const string BranchesAccessAll = "Organization.Branches.AccessAll";
    public const string UserBranchesManage = "Organization.UserBranches.Manage";
    public const string DepartmentsView = "Organization.Departments.View";
    public const string DepartmentsManage = "Organization.Departments.Manage";
    public const string SpecialtiesView = "Organization.Specialties.View";
    public const string SpecialtiesManage = "Organization.Specialties.Manage";

    public const string PatientsView = "Patients.View";
    public const string PatientsCreate = "Patients.Create";
    public const string PatientsUpdate = "Patients.Update";
    public const string PatientsDelete = "Patients.Delete";

    public const string DoctorsView = "Practitioners.Doctors.View";
    public const string DoctorsManage = "Practitioners.Doctors.Manage";

    public const string SchedulesView = "Scheduling.Schedules.View";
    public const string SchedulesManage = "Scheduling.Schedules.Manage";
    public const string AppointmentsView = "Scheduling.Appointments.View";
    public const string AppointmentsCreate = "Scheduling.Appointments.Create";
    public const string AppointmentsUpdate = "Scheduling.Appointments.Update";
    public const string AppointmentsCancel = "Scheduling.Appointments.Cancel";

    public const string EncountersView = "Clinical.Encounters.View";
    public const string EncountersManage = "Clinical.Encounters.Manage";
    public const string Icd10View = "Clinical.Icd10.View";
    public const string Icd10Manage = "Clinical.Icd10.Manage";
}

/// <param name="ModuleCode">Owning module; groups the permissions on the assignment screen.</param>
public sealed record PermissionDefinition(string Code, string ModuleCode, string NameEn, string NameAr);

public static class PermissionCatalog
{
    public static readonly IReadOnlyList<PermissionDefinition> All =
    [
        new(Permissions.PatientsView, "Patients", "View patients", "عرض المرضى"),
        new(Permissions.PatientsCreate, "Patients", "Register patients", "تسجيل المرضى"),
        new(Permissions.PatientsUpdate, "Patients", "Edit patients", "تعديل بيانات المرضى"),
        new(Permissions.PatientsDelete, "Patients", "Delete patients", "حذف المرضى"),

        new(Permissions.AppointmentsView, "Scheduling", "View appointments", "عرض المواعيد"),
        new(Permissions.AppointmentsCreate, "Scheduling", "Book appointments", "حجز المواعيد"),
        new(Permissions.AppointmentsUpdate, "Scheduling", "Edit appointments", "تعديل المواعيد"),
        new(Permissions.AppointmentsCancel, "Scheduling", "Cancel appointments", "إلغاء المواعيد"),
        new(Permissions.SchedulesView, "Scheduling", "View doctor schedules", "عرض جداول الأطباء"),
        new(Permissions.SchedulesManage, "Scheduling", "Manage doctor schedules", "إدارة جداول الأطباء"),

        new(Permissions.EncountersView, "Clinical", "View visits and diagnoses", "عرض الزيارات والتشخيصات"),
        new(Permissions.EncountersManage, "Clinical", "Record visits, diagnoses and prescriptions", "تسجيل الزيارات والتشخيصات والوصفات"),
        new(Permissions.Icd10View, "Clinical", "View ICD-10 codes", "عرض أكواد ICD-10"),
        new(Permissions.Icd10Manage, "Clinical", "Manage ICD-10 codes", "إدارة أكواد ICD-10"),

        new(Permissions.DoctorsView, "Practitioners", "View doctors", "عرض الأطباء"),
        new(Permissions.DoctorsManage, "Practitioners", "Manage doctors", "إدارة الأطباء"),

        new(Permissions.BranchesView, "Organization", "View branches", "عرض الفروع"),
        new(Permissions.BranchesManage, "Organization", "Manage branches", "إدارة الفروع"),
        new(Permissions.BranchesAccessAll, "Organization", "Work in all branches", "العمل في كل الفروع"),
        new(Permissions.UserBranchesManage, "Organization", "Assign branches to users", "تحديد فروع المستخدمين"),
        new(Permissions.FacilitiesView, "Organization", "View facilities", "عرض المنشآت"),
        new(Permissions.FacilitiesManage, "Organization", "Manage facilities", "إدارة المنشآت"),
        new(Permissions.DepartmentsView, "Organization", "View departments", "عرض الأقسام"),
        new(Permissions.DepartmentsManage, "Organization", "Manage departments", "إدارة الأقسام"),
        new(Permissions.SpecialtiesView, "Organization", "View specialties", "عرض التخصصات"),
        new(Permissions.SpecialtiesManage, "Organization", "Manage specialties", "إدارة التخصصات"),

        new(Permissions.LookupsView, "ReferenceData", "View lookups", "عرض القوائم المرجعية"),
        new(Permissions.LookupsManage, "ReferenceData", "Manage lookups", "إدارة القوائم المرجعية"),

        new(Permissions.GeographyView, "Core", "View countries and cities", "عرض الدول والمدن"),
        new(Permissions.GeographyManage, "Core", "Manage countries and cities", "إدارة الدول والمدن"),
        new(Permissions.CurrenciesView, "Core", "View currencies", "عرض العملات"),
        new(Permissions.CurrenciesManage, "Core", "Manage currencies", "إدارة العملات"),
        new(Permissions.TaxCodesView, "Core", "View tax codes", "عرض أكواد الضرائب"),
        new(Permissions.TaxCodesManage, "Core", "Manage tax codes", "إدارة أكواد الضرائب"),
        new(Permissions.NumberSequencesView, "Core", "View number sequences", "عرض تسلسل الأرقام"),
        new(Permissions.NumberSequencesManage, "Core", "Manage number sequences", "إدارة تسلسل الأرقام"),

        new(Permissions.UsersView, "Identity", "View users", "عرض المستخدمين"),
        new(Permissions.UsersCreate, "Identity", "Create users", "إضافة المستخدمين"),
        new(Permissions.UsersUpdate, "Identity", "Edit users", "تعديل المستخدمين"),
        new(Permissions.UsersDelete, "Identity", "Delete users", "حذف المستخدمين"),
        new(Permissions.UsersResetPassword, "Identity", "Reset user passwords", "إعادة تعيين كلمات المرور"),
        new(Permissions.UsersManageSessions, "Identity", "Sign users out", "إنهاء جلسات المستخدمين"),

        new(Permissions.RolesView, "Security", "View roles", "عرض الأدوار"),
        new(Permissions.RolesCreate, "Security", "Create roles", "إضافة الأدوار"),
        new(Permissions.RolesUpdate, "Security", "Edit roles", "تعديل الأدوار"),
        new(Permissions.RolesDelete, "Security", "Delete roles", "حذف الأدوار"),
        new(Permissions.RolesAssignPermissions, "Security", "Assign permissions to roles", "تحديد صلاحيات الأدوار"),
        new(Permissions.UserPermissionsManage, "Security", "Manage user exceptions", "إدارة استثناءات المستخدمين")
    ];
}
