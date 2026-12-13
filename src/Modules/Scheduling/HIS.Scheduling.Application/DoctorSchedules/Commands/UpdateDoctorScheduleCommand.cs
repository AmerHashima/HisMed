using HIS.Scheduling.Contracts.DoctorSchedules;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Application.DoctorSchedules.Commands
{
    public sealed record UpdateDoctorScheduleCommand(UpdateDoctorSchdeuelDto DoctorSchdeuel):IRequest<CreateSingleScheduleResponse>
    {
    }
}
