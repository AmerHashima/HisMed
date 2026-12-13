using HIS.Organization.Contracts;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.Appointments.Commands;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Handlers;

public class CancelAppointmentHandler : IRequestHandler<CancelAppointmentCommand, bool>
{
    private readonly IAppointmentRepository _repository;
    private readonly IBranchAccessService _access;

    public CancelAppointmentHandler(IAppointmentRepository repository, IBranchAccessService access)
    {
        _repository = repository;
        _access = access;
    }

    public async Task<bool> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (appointment == null)
        {
            throw new InvalidOperationException($"Appointment with ID '{request.Id}' not found");
        }

        await _access.EnsureCanWriteAsync(cancellationToken, appointment.BranchId);

        // Update status to cancelled
        appointment.Status = "Cancelled";
        if (!string.IsNullOrEmpty(request.Reason))
        {
            appointment.Reason = request.Reason;
        }

        await _repository.UpdateAsync(appointment, cancellationToken);
        return true;
    }
}
