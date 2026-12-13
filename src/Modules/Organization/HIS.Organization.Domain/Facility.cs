using HIS.SharedKernel;

namespace HIS.Organization.Domain;

/// <summary>The legal entity that owns branches and whose tax data is printed on their invoices.</summary>
public sealed class Facility : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? CommercialRegistrationNumber { get; set; }
    public string? TaxNumber { get; set; }

    /// <summary>The operating licence issued by the ministry of health.</summary>
    public string? HealthLicenseNumber { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = string.Empty;
    public string TimeZoneId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    /// <summary>Egyptian tax numbers have 9 digits; Saudi VAT numbers have 15, starting and ending with 3.</summary>
    public static bool IsValidTaxNumber(string countryCode, string taxNumber) => countryCode.ToUpperInvariant() switch
    {
        "EG" => taxNumber.Length == 9 && taxNumber.All(char.IsAsciiDigit),
        "SA" => taxNumber.Length == 15 && taxNumber.All(char.IsAsciiDigit) && taxNumber[0] == '3' && taxNumber[^1] == '3',
        _ => true
    };
}
