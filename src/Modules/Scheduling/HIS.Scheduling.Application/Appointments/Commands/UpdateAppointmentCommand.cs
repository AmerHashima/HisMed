using HIS.Scheduling.Contracts.Appointments;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Commands;

public record UpdateAppointmentCommand(UpdateAppointmentDto Appointment) : IRequest<AppointmentDto>;