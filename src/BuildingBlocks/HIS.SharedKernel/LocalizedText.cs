using System.Globalization;

namespace HIS.SharedKernel;

/// <summary>User-facing text written in both supported languages, resolved for the current request.</summary>
public static class LocalizedText
{
    public static string Pick(string english, string arabic) =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? arabic : english;
}
