using HIS.Scheduling.Contracts.DoctorSchedules;
using MediatR;

namespace HIS.Scheduling.Application.DoctorSchedules.Queries
{
    public sealed record GetDoctorSchdeuleListQuery():IRequest<IEnumerable<CreateSingleScheduleResponse>>
    {
    }
}
