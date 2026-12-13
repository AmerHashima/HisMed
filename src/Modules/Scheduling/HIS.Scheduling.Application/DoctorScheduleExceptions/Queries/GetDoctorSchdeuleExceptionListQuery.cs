using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using MediatR;

namespace HIS.Scheduling.Application.DoctorScheduleExceptions.Queries
{
    public  sealed record GetDoctorSchdeuleExceptionListQuery(Guid? DoctorId,DateOnly? ExceptionDate,TimeOnly? StartTime ):IRequest<IEnumerable<DoctorScheduleExceptionResponseDto>>
    {
    }
}
