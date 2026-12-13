using HIS.Contracts;
using HIS.SharedKernel;
using Microsoft.AspNetCore.Http;

namespace HIS.Infrastructure.Common;

public static class ApiHttpResponses
{
    public static IResult Ok<T>(T data, string message) => Results.Ok(ApiResponse<T>.Ok(data, message));

    public static IResult From<T>(Result<T> result, string successMessage) => result.IsSuccess
        ? Ok(result.Value, successMessage)
        : Failure(result.Error);

    public static IResult Failure(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Results.Json(
            ApiResponse<object?>.Fail(error.Description, statusCode: statusCode),
            statusCode: statusCode);
    }
}

