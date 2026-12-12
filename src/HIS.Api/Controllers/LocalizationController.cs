using System.Globalization;
using HIS.Api.Localization;
using HIS.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIS.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/localization")]
public sealed class LocalizationController(IApiLocalizer localizer) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<object>> GetConfiguration()
    {
        var data = new
        {
            currentLanguage = localizer.Language,
            direction = localizer.Direction,
            supportedLanguages = new[]
            {
                new { code = "ar", name = "Arabic", nativeName = "العربية", direction = "rtl" },
                new { code = "en", name = "English", nativeName = "English", direction = "ltr" }
            },
            usage = new
            {
                header = "Accept-Language: ar or en",
                queryString = "?culture=ar or ?culture=en",
                cookie = ".AspNetCore.Culture=c=ar|uic=ar"
            }
        };

        return Ok(ApiResponse<object>.SuccessResult(data, localizer["OperationCompleted"]));
    }

    [HttpPost("{language}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<ApiResponse<object>> SetLanguage(string language)
    {
        var normalizedLanguage = language.Trim().ToLowerInvariant();
        if (normalizedLanguage is not ("ar" or "en"))
        {
            return BadRequest(ApiResponse.ErrorResult(localizer["UnsupportedLanguage"]));
        }

        var cookieValue = $"c={normalizedLanguage}|uic={normalizedLanguage}";
        Response.Cookies.Append(".AspNetCore.Culture", cookieValue, new CookieOptions
        {
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Expires = DateTimeOffset.UtcNow.AddYears(1)
        });

        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(normalizedLanguage);
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(normalizedLanguage);

        var data = new
        {
            language = normalizedLanguage,
            direction = normalizedLanguage == "ar" ? "rtl" : "ltr"
        };

        return Ok(ApiResponse<object>.SuccessResult(data,
            normalizedLanguage == "ar" ? "تم تغيير اللغة بنجاح" : "Language changed successfully"));
    }
}
