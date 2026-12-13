namespace HIS.Organization.Contracts.Facilities;

public sealed record FacilityDto(
    Guid Id,
    string Code,
    string NameEn,
    string NameAr,
    string? CommercialRegistrationNumber,
    string? TaxNumber,
    string? HealthLicenseNumber,
    string CountryCode,
    string CurrencyCode,
    string TimeZoneId,
    bool IsActive);

/// <param name="TimeZoneId">IANA id, for example Africa/Cairo.</param>
public sealed record SaveFacilityRequest(
    string Code,
    string NameEn,
    string NameAr,
    string? CommercialRegistrationNumber,
    string? TaxNumber,
    string? HealthLicenseNumber,
    string CountryCode,
    string CurrencyCode,
    string TimeZoneId,
    bool IsActive = true);
