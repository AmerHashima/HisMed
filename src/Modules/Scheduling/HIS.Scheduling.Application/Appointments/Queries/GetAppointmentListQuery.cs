using HIS.Scheduling.Contracts.Appointments;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Queries;

public record GetAppointmentListQuery(
    Guid? PatientId = null,
    Guid? DoctorId = null,
    DateTime? Date = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null
) : IRequest<IEnumerable<AppointmentDto>>;