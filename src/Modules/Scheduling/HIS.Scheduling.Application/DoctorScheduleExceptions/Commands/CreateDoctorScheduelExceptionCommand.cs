using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Application.DoctorScheduleExceptions.Commands
{
    public sealed record CreateDoctorScheduelExceptionCommand(CreateDoctorScheduleExceptionDto DoctorScheduelException) :IRequest<DoctorScheduleExceptionResponseDto>
    {
    }
}
