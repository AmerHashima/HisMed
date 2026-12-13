namespace HIS.Security.Contracts;

public static class Permissions
{
    public const string UsersView = "Identity.Users.View";
    public const string UsersManage = "Identity.Users.Manage";
    public const string RolesView = "Security.Roles.View";
    public const string RolesManage = "Security.Roles.Manage";
    public const string LookupsView = "ReferenceData.Lookups.View";
    public const string LookupsManage = "ReferenceData.Lookups.Manage";
    public const string BranchesView = "Organization.Branches.View";
    public const string BranchesManage = "Organization.Branches.Manage";
    public const string PatientsView = "Patients.View";
    public const string PatientsManage = "Patients.Manage";
    public const string AppointmentsView = "Scheduling.Appointments.View";
    public const string AppointmentsManage = "Scheduling.Appointments.Manage";
    public const string ClinicalView = "Clinical.View";
    public const string ClinicalManage = "Clinical.Manage";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(
        [
            UsersView, UsersManage, RolesView, RolesManage,
            LookupsView, LookupsManage, BranchesView, BranchesManage,
            PatientsView, PatientsManage, AppointmentsView, AppointmentsManage,
            ClinicalView, ClinicalManage
        ],
        StringComparer.OrdinalIgnoreCase);
}

public sealed record CurrentUserSecurity(
    Guid UserId,
    Guid? RoleId,
    string? RoleName,
    IReadOnlyCollection<string> Permissions);

public interface IUserPermissionService
{
    Task<IReadOnlySet<string>> GetPermissionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> HasPermissionAsync(
        Guid userId,
        string permission,
        CancellationToken cancellationToken = default);
}
