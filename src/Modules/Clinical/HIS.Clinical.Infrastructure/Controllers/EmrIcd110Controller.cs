using HIS.Clinical.Application.Icd110.Commands;
using HIS.Clinical.Application.Icd110.Queries;
using HIS.Clinical.Contracts.Icd110;
using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Infrastructure.Common.Web;
using AutoMapper;
using HIS.Security.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HIS.Clinical.Infrastructure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmrIcd110Controller : BaseApiController
    {
        private readonly IMediator mediator;
        private readonly IMapper mapper;

        public EmrIcd110Controller(IMediator mediator, IMapper mapper)
        {
            this.mediator = mediator;
            this.mapper = mapper;
        }
        [HttpPost]
        [Authorize(Permissions.Icd10Manage)]
        public async Task<ActionResult<ApiResponse<EmrResponseDto>>> CreateEmr([FromBody] CreateEmr_icd110Dto request)
        {
            try
            {
                var emr = await mediator.Send(new CreateEmrIcd110Command(request));


                return SuccessResponse(emr, "Emr Created successfully");
            }
            catch (HIS.Application.Common.Exceptions.ValidationException ex)
            {
                return ErrorResponse<EmrResponseDto>("Validation failed", 400, ex.Errors.SelectMany(e => e.Value).ToList());
            }
            catch (Exception ex)
            {
                return ErrorResponse<EmrResponseDto>(ex.Message, 500);
            }

        }

        [HttpPut("{Id}")]
        [Authorize(Permissions.Icd10Manage)]
        public async Task<ActionResult<ApiResponse<EmrResponseDto>>> UpdateEmr(Guid Id,[FromBody] UpdateEmrIcd110Dto request)
        {
            try
            {
                if (Id != request.Oid)
                    return ErrorResponse<EmrResponseDto>("EmrIcd110 ID mismatch", 400);
                var emr = await mediator.Send(new UpdateEmrIcd110Command(request));

                return SuccessResponse(emr, "emr Updated successfully");
            }
            catch (HIS.Application.Common.Exceptions.ValidationException ex)
            {
                return ErrorResponse<EmrResponseDto>("Validation failed", 400, ex.Errors.SelectMany(e => e.Value).ToList());
            }
            catch (Exception ex)
            {
                return ErrorResponse<EmrResponseDto>(ex.Message, 500);
            }
        }
        [HttpDelete("{Id}")]
        [Authorize(Permissions.Icd10Manage)]
        public async Task<ActionResult<ApiResponse>> DeleteEmr(Guid Id)
        {
            try
            {
                var emr = await mediator.Send(new DeleteEmrIcd110Command(Id));

                if (!emr)
                    return ErrorResponse("Emr not found", 404);

                return SuccessResponse("Emr deleted successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse($"Error deleting Emr: {ex.Message}", 500);
            }

        }
        [HttpPost("query")]
        [Authorize(Permissions.Icd10View)]
        public async Task<ActionResult<ApiResponse<PagedResult<EmrResponseDto>>>> GetEmrData([FromQuery] QueryRequest request)
        {
            try
            {
                var emr = await mediator.Send(new GetEmrIcd110DataQuery(request));
                return SuccessResponse(emr, "emr data retrieved successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<PagedResult<EmrResponseDto>>($"Error retrieving emr data: {ex.Message}", 500);
            }
        }
        [HttpGet("{Id}")]
        [Authorize(Permissions.Icd10View)]
        public async Task<ActionResult<ApiResponse<EmrResponseDto>>> GetEmrById(Guid Id)
        {
            var Emr = await mediator.Send(new GetEmrIcd110ByIdQuery(Id));
            if (Emr == null)
                return ErrorResponse<EmrResponseDto>("emr  NotFound", 404);
            return SuccessResponse(Emr, "emr data retrieved successfully");

        }
        [HttpGet]
        [Authorize(Permissions.Icd10View)]
        public async Task<ActionResult<ApiResponse<IEnumerable<EmrResponseDto>>>> GetDoctorSchdeules(
            [FromQuery] int? Level,
            [FromQuery] string? CodeId,
               [FromQuery] int? AustCode,
               [FromQuery] int? Sex)   
        {
            try
            {
                var query = await mediator.Send(new GetEmrIcd110ListQuery(Level,CodeId,AustCode,Sex));
                return SuccessResponse(query, "emr retrieved successfully");
            }
            catch (Exception ex)
            {
                return ErrorResponse<IEnumerable<EmrResponseDto>>(ex.Message, 500);
            }
        }
    }
}
