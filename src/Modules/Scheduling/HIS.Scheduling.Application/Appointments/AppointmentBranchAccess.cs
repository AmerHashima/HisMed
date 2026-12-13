using HIS.Application.Common.Exceptions;
using HIS.Organization.Contracts;
using HIS.SharedKernel;

namespace HIS.Scheduling.Application.Appointments;

internal static class AppointmentBranchAccess
{
    /// <summary>Refuses to write an appointment in a branch where the current user does not work.</summary>
    public static async Task EnsureCanWriteAsync(
        this IBranchAccessService access, CancellationToken cancellationToken, params Guid?[] branchIds)
    {
        var scope = await access.GetCurrentScopeAsync(cancellationToken);
        if (branchIds.Any(branchId => !scope.Includes(branchId)))
            throw new ForbiddenException(LocalizedText.Pick(
                "You do not work in this branch.", "هذا الفرع خارج الفروع المسموحة لك."));
    }
}
