using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Infrastructure.Common.Web;
using HIS.Scheduling.Application.DoctorScheduleExceptions.Commands;
using HIS.Scheduling.Application.DoctorScheduleExceptions.Queries;
using HIS.Scheduling.Contracts.DoctorScheduleExceptions;
using HIS.Security.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIS.Scheduling.Infrastructure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DoctorScheduleExceptionController : BaseApiController
    {
        private readonly IMediator mediator;

        public DoctorScheduleExceptionController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpPost]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse<DoctorScheduleExceptionResponseDto>>> CreateDoctorScheduleException([FromBody] CreateDoctorScheduleExceptionDto request)
        {
            try
            {
                var result = await mediator.Send(new CreateDoctorScheduelExceptionCommand(request));
                return SuccessResponse(result, "Doctor Schedule Exception Has cretaed sucessfully!");
            }
            catch (Exception ex)
            {
                return ErrorResponse<DoctorScheduleExceptionResponseDto>(ex.Message, 500);
            }
        }
        [HttpPut("{Id}")]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse<DoctorScheduleExceptionResponseDto>>> UpdateDoctorSchedule(Guid Id, [FromBody] UpdateDoctorScheduleExceptionDto request)
        {
            try
            {
                if (Id != request.Oid)
                    return ErrorResponse<DoctorScheduleExceptionResponseDto>("DoctorSchedule ID mismatch", 400);

                var command = await mediator.Send(new UpdateDoctorScheduleCommand(request));
                return SuccessResponse(command, "DoctorScheduelException is updated sucessfully!");
            }
            catch (Exception ex)
            {
                return ErrorResponse<DoctorScheduleExceptionResponseDto>(ex.Message, 500);
            }

        }
        [HttpDelete("{Id}")]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse>> DeleteDoctorScheduleException(Guid Id)
        {
            try
            {
                var ScheduleException = await mediator.Send(new DeleteDoctorScheduleExceptionCommand(Id));
                if (ScheduleException)
                    return SuccessResponse("DoctorScheduleException deleted successfully");
                return ErrorResponse("DoctorScheduleException not found", 404);
            }
            catch (Exception ex)
            {
                return ErrorResponse(ex.Message,500);
            }

        }
        [HttpPost("query")]
        [Authorize(Permissions.SchedulesView)]
        public async Task<ActionResult<ApiResponse<PagedResult<DoctorScheduleExceptionResponseDto>>>> GetDoctorScheduelExceptionsData([FromBody] QueryRequest request)
        {
            try
            {
                var scheduelException = await mediator.Send(new GetAllDoctorsScheduleExceptionQuery(request));
                return SuccessResponse(scheduelException, "Doctor data retrieved successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse < PagedResult<DoctorScheduleExceptionResponseDto>>($"Error retrieving doctorScheduel data: {ex.Message}", 500);
            }
        }
        [HttpGet("{Id}")]
        [Authorize(Permissions.SchedulesView)]
        public async Task<ActionResult<ApiResponse<DoctorScheduleExceptionResponseDto>>> GetDoctorScheduelExceptionById(Guid Id)
        {
            var ScheduelException = await mediator.Send(new GetDoctorScheduelExceptionByIdQuery(Id));
            if (ScheduelException == null)
                return ErrorResponse<DoctorScheduleExceptionResponseDto>("DoctorSchedule NotFound", 404);
            return SuccessResponse(ScheduelException, "DoctorScheduel data retrieved successfully");
        }
        [HttpGet]
        [Authorize(Permissions.SchedulesView)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DoctorScheduleExceptionResponseDto>>>> GetdoctorSchdeulesException
          (
            [FromQuery] Guid? DoctorId,
            [FromQuery] DateOnly? ExceptionDate,
            [FromQuery] TimeOnly? StartTime
          )
        {
            try
            {
                var query = await mediator.Send(new GetDoctorSchdeuleExceptionListQuery(DoctorId,ExceptionDate ,StartTime));
                return SuccessResponse(query, "Doctor Schdeduels Exceptions retrieved successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<IEnumerable<DoctorScheduleExceptionResponseDto>>(ex.Message, 500);
            }
        }
    }
}
