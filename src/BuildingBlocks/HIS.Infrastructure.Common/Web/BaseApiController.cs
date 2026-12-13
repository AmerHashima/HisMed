using HIS.Contracts;
using HIS.Contracts.Localization;
using Microsoft.AspNetCore.Mvc;

namespace HIS.Infrastructure.Common.Web;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    private IApiLocalizer Localizer => HttpContext.RequestServices.GetRequiredService<IApiLocalizer>();

    protected ActionResult<ApiResponse<T>> SuccessResponse<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message ?? Localizer["OperationCompleted"]) with { TraceId = HttpContext.TraceIdentifier });

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(T data, string actionName, object routeValues, string? message = null) =>
        CreatedAtAction(
            actionName,
            routeValues,
            ApiResponse<T>.Ok(data, message ?? Localizer["ResourceCreated"], StatusCodes.Status201Created) with { TraceId = HttpContext.TraceIdentifier });

    protected ActionResult<ApiResponse> SuccessResponse(string? message = null) =>
        Ok(ApiResponse.Ok(message ?? Localizer["OperationCompleted"]) with { TraceId = HttpContext.TraceIdentifier });

    protected ActionResult<ApiResponse> NoContentResponse() => NoContent();

    protected ActionResult<ApiResponse<T>> ErrorResponse<T>(string message, int statusCode = 400, List<string>? errors = null, string? innerException = null) =>
        StatusCode(statusCode, ApiResponse<T>.Fail(message, General(errors), statusCode) with
        {
            InnerException = innerException,
            TraceId = HttpContext.TraceIdentifier
        });

    protected ActionResult<ApiResponse> ErrorResponse(string message, int statusCode = 400, List<string>? errors = null, string? innerException = null) =>
        StatusCode(statusCode, ApiResponse.Fail(message, General(errors), statusCode) with
        {
            InnerException = innerException,
            TraceId = HttpContext.TraceIdentifier
        });

    private static Dictionary<string, string[]>? General(List<string>? errors) =>
        errors is { Count: > 0 } ? new() { ["General"] = [.. errors] } : null;
}
