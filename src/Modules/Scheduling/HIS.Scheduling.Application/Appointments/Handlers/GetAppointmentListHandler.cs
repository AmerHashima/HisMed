using AutoMapper;
using HIS.Organization.Contracts;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.Appointments.Queries;
using HIS.Scheduling.Contracts.Appointments;
using MediatR;

namespace HIS.Scheduling.Application.Appointments.Handlers;

public class GetAppointmentListHandler(IAppointmentRepository repository, IBranchAccessService access, IMapper mapper)
    : IRequestHandler<GetAppointmentListQuery, IEnumerable<AppointmentDto>>
{
    public async Task<IEnumerable<AppointmentDto>> Handle(GetAppointmentListQuery request, CancellationToken cancellationToken)
    {
        var scope = await access.GetCurrentScopeAsync(cancellationToken);
        return mapper.Map<IEnumerable<AppointmentDto>>(await repository.SearchAsync(request, scope, cancellationToken));
    }
}
