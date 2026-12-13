using HIS.Scheduling.Contracts.Appointments;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Commands;

public record CreateAppointmentCommand(CreateAppointmentDto Appointment) : IRequest<AppointmentDto>;