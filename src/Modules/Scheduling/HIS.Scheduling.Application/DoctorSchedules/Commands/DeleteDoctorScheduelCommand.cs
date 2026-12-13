using MediatR;

namespace HIS.Scheduling.Application.DoctorSchedules.Commands
{
    public sealed record DeleteDoctorScheduelCommand(Guid Id):IRequest<bool>
    {

    }
}
