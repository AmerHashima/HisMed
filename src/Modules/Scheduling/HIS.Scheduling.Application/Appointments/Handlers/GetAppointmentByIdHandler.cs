using AutoMapper;
using HIS.Organization.Contracts;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.Appointments.Queries;
using HIS.Scheduling.Contracts.Appointments;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Handlers;

public class GetAppointmentByIdHandler(IAppointmentRepository repository, IBranchAccessService access, IMapper mapper)
    : IRequestHandler<GetAppointmentByIdQuery, AppointmentDto?>
{
    public async Task<AppointmentDto?> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        var appointment = await repository.GetAppointmentWithDetailsAsync(request.Id, cancellationToken);
        if (appointment is null || !(await access.GetCurrentScopeAsync(cancellationToken)).Includes(appointment.BranchId))
            return null;
        return mapper.Map<AppointmentDto>(appointment);
    }
}
