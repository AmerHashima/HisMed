using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Scheduling.Application.DoctorScheduleExceptions.Queries
{
    public sealed record  GetDoctorScheduelExceptionByIdQuery(Guid id):IRequest<DoctorScheduleExceptionResponseDto?>
    {
    }
}
