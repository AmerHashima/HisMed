using HIS.Scheduling.Contracts.DoctorSchedules;
using MediatR;

namespace HIS.Scheduling.Application.DoctorSchedules.Queries
{
    public sealed record GetDoctorSchedualByIdQuery(Guid Id):IRequest<CreateSingleScheduleResponse?>
    {
    }
}
