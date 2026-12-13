using HIS.Scheduling.Contracts.Appointments;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Queries;

public record GetAppointmentByIdQuery(Guid Id) : IRequest<AppointmentDto?>;