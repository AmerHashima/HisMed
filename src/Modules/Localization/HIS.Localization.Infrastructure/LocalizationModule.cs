using System.Globalization;
using HIS.Contracts;
using HIS.Contracts.Localization;
using HIS.Localization.Contracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HIS.Localization.Infrastructure;

public static class LocalizationModule
{
    public static IServiceCollection AddLocalizationModule(this IServiceCollection services)
    {
        services.AddScoped<IApiLocalizer, ApiLocalizer>();
        return services;
    }

    public static IEndpointRouteBuilder MapLocalizationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/localization")
            .WithTags("Localization")
            .AllowAnonymous();

        group.MapGet("/", GetConfiguration)
            .WithName("GetLocalizationConfiguration")
            .Produces<ApiResponse<LocalizationConfiguration>>(StatusCodes.Status200OK);

        group.MapPost("/{language}", SetLanguage)
            .WithName("SetLanguage")
            .Produces<ApiResponse<LanguageSelection>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object?>>(StatusCodes.Status400BadRequest);

        return endpoints;
    }

    private static IResult GetConfiguration(IApiLocalizer localizer)
    {
        var configuration = new LocalizationConfiguration(
            localizer.Language,
            localizer.Direction,
            [
                new("ar", "Arabic", "العربية", "rtl"),
                new("en", "English", "English", "ltr")
            ],
            new(
                "Accept-Language: ar or en",
                "?culture=ar or ?culture=en",
                ".AspNetCore.Culture=c=ar|uic=ar"));

        return Results.Ok(ApiResponse<LocalizationConfiguration>.Ok(
            configuration,
            localizer["OperationCompleted"]));
    }

    private static IResult SetLanguage(
        string language,
        HttpContext context,
        IApiLocalizer localizer)
    {
        var normalizedLanguage = language.Trim().ToLowerInvariant();
        if (normalizedLanguage is not ("ar" or "en"))
        {
            return Results.BadRequest(ApiResponse<object?>.Fail(
                localizer["UnsupportedLanguage"],
                statusCode: StatusCodes.Status400BadRequest));
        }

        context.Response.Cookies.Append(
            ".AspNetCore.Culture",
            $"c={normalizedLanguage}|uic={normalizedLanguage}",
            new CookieOptions
            {
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = context.Request.IsHttps,
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });

        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(normalizedLanguage);
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(normalizedLanguage);

        var selection = new LanguageSelection(
            normalizedLanguage,
            normalizedLanguage == "ar" ? "rtl" : "ltr");
        var message = normalizedLanguage == "ar"
            ? "تم تغيير اللغة بنجاح"
            : "Language changed successfully";

        return Results.Ok(ApiResponse<LanguageSelection>.Ok(selection, message));
    }
}
