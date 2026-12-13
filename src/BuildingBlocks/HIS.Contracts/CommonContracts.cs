using System.Globalization;

namespace HIS.Contracts;

public record ApiResponse<T>
{
    public bool Success { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }
    public IDictionary<string, string[]>? Errors { get; init; }
    public string? InnerException { get; init; }
    public int StatusCode { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public string? TraceId { get; init; }
    public string Language { get; init; } = CurrentLanguage;
    public string Direction { get; init; } = CurrentLanguage == "ar" ? "rtl" : "ltr";

    private static string CurrentLanguage =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "ar" : "en";

    public static ApiResponse<T> Ok(T data, string message, int statusCode = 200) => new()
    {
        Success = true,
        Message = message,
        Data = data,
        StatusCode = statusCode
    };

    public static ApiResponse<T> Fail(
        string message,
        IDictionary<string, string[]>? errors = null,
        int statusCode = 400) => new()
    {
        Success = false,
        Message = message,
        Errors = errors,
        StatusCode = statusCode
    };
}

/// <summary>Response envelope for operations that return no payload.</summary>
public sealed record ApiResponse : ApiResponse<object>
{
    public static ApiResponse Ok(string message, int statusCode = 200) => new()
    {
        Success = true,
        Message = message,
        StatusCode = statusCode
    };

    public static new ApiResponse Fail(
        string message,
        IDictionary<string, string[]>? errors = null,
        int statusCode = 400) => new()
    {
        Success = false,
        Message = message,
        Errors = errors,
        StatusCode = statusCode
    };
}

public sealed record EntityIdResponse(Guid Id);
public sealed record PageRequest(int Page = 1, int PageSize = 20, string? Search = null);
public sealed record PageResponse<T>(IReadOnlyCollection<T> Items, int Page, int PageSize, long TotalCount);
