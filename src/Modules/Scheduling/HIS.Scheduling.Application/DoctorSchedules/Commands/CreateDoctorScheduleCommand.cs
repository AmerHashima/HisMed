using HIS.Scheduling.Contracts.DoctorSchedules;
using MediatR;

namespace HIS.Scheduling.Application.DoctorSchedules.Commands
{
    public sealed record CreateDoctorScheduleCommand(CreateDoctorScheduleDto DoctorSechedule):IRequest<CreateSingleScheduleResponse>
    {
    }
}
