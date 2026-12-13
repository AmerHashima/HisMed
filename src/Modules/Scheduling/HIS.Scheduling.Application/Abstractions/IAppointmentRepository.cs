using HIS.Application.Common.Abstractions;
using HIS.Organization.Contracts;
using HIS.Scheduling.Application.Appointments.Queries;
using HIS.Scheduling.Domain;

namespace HIS.Scheduling.Application.Abstractions;

public interface IAppointmentRepository : IBaseRepository<Appointment>
{
    Task<IReadOnlyCollection<Appointment>> SearchAsync(
        GetAppointmentListQuery filter, BranchScope scope, CancellationToken cancellationToken = default);

    /// <summary>Checked across every branch: a doctor cannot be in two places at once.</summary>
    Task<bool> IsDoctorBookedAsync(Guid doctorId, DateTime at, CancellationToken cancellationToken = default);

    Task<Appointment?> GetAppointmentWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}
