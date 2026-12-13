using HIS.Security.Contracts;

namespace HIS.Security.Infrastructure.Persistence;

/// <summary>The starting point for each kind of role. Administrators change it later from the role screen.</summary>
internal static class DefaultRolePermissions
{
    /// <summary>Lists that forms everywhere depend on; none of them contains patient data.</summary>
    private static readonly string[] Everyone =
    [
        Permissions.LookupsView,
        Permissions.GeographyView,
        Permissions.CurrenciesView,
        Permissions.BranchesView,
        Permissions.DepartmentsView,

        // Roles that exist when branch access is introduced keep working in every branch, as before. Taking this
        // away from a role limits its users to the branches assigned to them.
        Permissions.BranchesAccessAll,
        Permissions.SpecialtiesView,
        Permissions.DoctorsView
    ];

    private static readonly string[] Doctor =
    [
        Permissions.PatientsView,
        Permissions.AppointmentsView,
        Permissions.SchedulesView,
        Permissions.EncountersView,
        Permissions.EncountersManage,
        Permissions.Icd10View
    ];

    private static readonly string[] Nurse =
    [
        Permissions.PatientsView,
        Permissions.AppointmentsView,
        Permissions.SchedulesView,
        Permissions.EncountersView,
        Permissions.Icd10View
    ];

    private static readonly string[] Reception =
    [
        Permissions.PatientsView,
        Permissions.PatientsCreate,
        Permissions.PatientsUpdate,
        Permissions.AppointmentsView,
        Permissions.AppointmentsCreate,
        Permissions.AppointmentsUpdate,
        Permissions.AppointmentsCancel,
        Permissions.SchedulesView
    ];

    public static IEnumerable<string> For(string roleName)
    {
        // Matched by name because the seeded roles may have been recreated with other ids.
        bool Is(string kind) => roleName.Contains(kind, StringComparison.OrdinalIgnoreCase);

        return Is("Doctor") ? [.. Everyone, .. Doctor]
            : Is("Nurse") ? [.. Everyone, .. Nurse]
            : Is("Reception") ? [.. Everyone, .. Reception]
            : Everyone;
    }
}
