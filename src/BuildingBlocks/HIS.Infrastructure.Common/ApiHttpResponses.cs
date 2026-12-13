using HIS.Contracts;
using HIS.SharedKernel;
using Microsoft.AspNetCore.Http;

namespace HIS.Infrastructure.Common;

public static class ApiHttpResponses
{
    private static string Completed =>
        LocalizedText.Pick("Operation completed successfully", "تمت العملية بنجاح");

    public static IResult Ok<T>(T data, string? message = null) =>
        Results.Ok(ApiResponse<T>.Ok(data, message ?? Completed));

    public static IResult From<T>(Result<T> result, string? successMessage = null) => result.IsSuccess
        ? Ok(result.Value, successMessage)
        : Failure(result.Error);

    public static IResult From(Result result, string? successMessage = null) => result.IsSuccess
        ? Results.Ok(ApiResponse.Ok(successMessage ?? Completed))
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

