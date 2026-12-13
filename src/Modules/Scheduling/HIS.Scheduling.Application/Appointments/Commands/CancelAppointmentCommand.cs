using MediatR;

namespace HIS.Scheduling.Application.Appointments.Commands;

public record CancelAppointmentCommand(Guid Id, string? Reason = null) : IRequest<bool>;