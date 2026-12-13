using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Infrastructure.Common.Web;
using HIS.Scheduling.Application.DoctorSchedules.Commands;
using HIS.Scheduling.Application.DoctorSchedules.Queries;
using HIS.Scheduling.Contracts.DoctorSchedules;
using AutoMapper;
using HIS.Security.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIS.Scheduling.Infrastructure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DoctorScheduleController : BaseApiController
    {
        private readonly IMediator mediator;
        

        public DoctorScheduleController(IMediator mediator)
        {
            this.mediator = mediator;
            
        }
        [HttpPost]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse<CreateSingleScheduleResponse>>> CreateDoctorSchedule([FromBody] CreateDoctorScheduleDto request)
        {
            try
            {
                var Scheduel = await mediator.Send(new CreateDoctorScheduleCommand(request));

                //return CreatedResponse(Scheduel, nameof(GetDoctorById), new { id = Scheduel. }, "Doctor created successfully");
                return SuccessResponse(Scheduel, "DoctorSchedule Created successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<CreateSingleScheduleResponse>(ex.Message, 500);
            }

        }
        [HttpPost("AddDoctorScheduleBulk")]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse<DoctorScheduleMasterDetailDto>>> CreateDoctorScheduleBulk([FromBody] CreateDoctorScheduleBulkDto request)
        {
            try
            {
                var schdeuels = await mediator.Send(new CreateDoctorScheduleBulkCommand(request));
                return SuccessResponse(schdeuels, "Schedules Added successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<DoctorScheduleMasterDetailDto>(ex.Message, 500, innerException: ex.InnerException?.Message);
            }
        }
        [HttpPut("{id}")]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse<CreateSingleScheduleResponse>>> UpdateDoctorScheduel(Guid id, [FromBody] UpdateDoctorSchdeuelDto request)
        {
            try
            {
                if (id != request.Oid)
                    return ErrorResponse<CreateSingleScheduleResponse>("DoctorSchedule ID mismatch", 400);
                var Scheduel = await mediator.Send(new UpdateDoctorScheduleCommand(request));

                return SuccessResponse(Scheduel, "Doctor Schedule Created successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<CreateSingleScheduleResponse>(ex.Message, 500);
            }
        }
        [HttpDelete("{Id}")]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse>> DeleteDoctorScheduel(Guid Id)
        {
            try
            {
                var Scheduel = await mediator.Send(new DeleteDoctorScheduelCommand(Id));

                if (!Scheduel)
                    return ErrorResponse("DoctorSchedule not found", 404);

                return SuccessResponse("DoctorSchedule deleted successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse($"Error deleting doctorSchedule: {ex.Message}", 500);
            }

        }
        [HttpPost("query")]
        [Authorize(Permissions.SchedulesView)]
        public async Task<ActionResult<ApiResponse<PagedResult<ScheduleWithNoDetailsDto>>>> GetDoctorScheduelData([FromBody] QueryRequest request)
        {
            try
            {
                var scheduel = await mediator.Send(new GetDoctorScheduleDataQuery(request));
                return SuccessResponse(scheduel, "Doctor data retrieved successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<PagedResult<ScheduleWithNoDetailsDto>>($"Error retrieving doctorScheduel data: {ex.Message}", 500);
            }
        }
        [HttpGet("{Id}")]
        [Authorize(Permissions.SchedulesView)]
        public async Task<ActionResult<ApiResponse<CreateSingleScheduleResponse>>> GetDoctorById(Guid Id)
        {
            try
            {
                var Scheduel = await mediator.Send(new GetDoctorSchedualByIdQuery(Id));
                if (Scheduel == null)
                    return ErrorResponse<CreateSingleScheduleResponse>("DoctorSchedule NotFound", 404);
                return SuccessResponse(Scheduel, "DoctorScheduel data retrieved successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<CreateSingleScheduleResponse>(ex.Message, 500);
            }
        }
      
       
        [HttpGet]
        [Authorize(Permissions.SchedulesView)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ScheduleWithNoDetailsDto>>>> GetDoctorSchdeules()
        {
            try
            {
                var query = await mediator.Send(new GetDoctorScheduleWithoutDetailsQuery());
                return SuccessResponse(query, "Doctor Schdeduels Detials retrieved successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<IEnumerable<ScheduleWithNoDetailsDto>>(ex.Message, 500);
            }
        }


        [HttpPost("detail")]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse<DoctorSchedulesListDto>>> CreateDoctorScheduleDetail([FromBody] CreateDetailDto request)
        {
            try
            {
                var schdeuels = await mediator.Send(new CreateDetailsCommand(request));
                return SuccessResponse(schdeuels, "Schedule Details Added successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<DoctorSchedulesListDto>(ex.Message, 500);
            }
        }

        [HttpPut("detail/{Id}")]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse<DoctorSchedulesListDto>>> UpdateDoctorScheduleDetails([FromBody] UpdateDetailsDto request)
        {
            try
            {
                var Scheduel = await mediator.Send(new UpdateDoctorScheduleDetailsCommand(request));

                return SuccessResponse(Scheduel, "Doctor Schedule Created successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<DoctorSchedulesListDto>(ex.Message, 500);
            }

        }
       

        [HttpDelete("Detail/{Id}")]
        [Authorize(Permissions.SchedulesManage)]
        public async Task<ActionResult<ApiResponse>> DeleteDoctorScheduleDetails(Guid Id)
        {
            try
            {
                var Scheduel = await mediator.Send(new DeleteDoctorScheduleDetailCommand(Id));

                if (!Scheduel)
                    return ErrorResponse("Doctor Schedule Details not found", 404);

                return SuccessResponse("Doctor Schedule Details deleted successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse($"Error deleting doctorScheduleDetails: {ex.Message}", 500);
            }

        }

    }
}
