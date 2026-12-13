namespace HIS.Core.Contracts;

public sealed record CountryDto(Guid Id, string Code, string NameEn, string NameAr, bool IsActive);
public sealed record SaveCountryRequest(string Code, string NameEn, string NameAr, bool IsActive = true);

public sealed record CityDto(Guid Id, Guid CountryId, string Code, string NameEn, string NameAr, bool IsActive);
public sealed record SaveCityRequest(Guid CountryId, string Code, string NameEn, string NameAr, bool IsActive = true);

public sealed record CurrencyDto(
    Guid Id, string Code, string NameEn, string NameAr, string? Symbol, byte DecimalPlaces, bool IsActive);
public sealed record SaveCurrencyRequest(
    string Code, string NameEn, string NameAr, string? Symbol, byte DecimalPlaces = 2, bool IsActive = true);

/// <param name="Treatment">Standard, ZeroRated or Exempt.</param>
public sealed record TaxCodeDto(
    Guid Id, Guid CountryId, string Code, string NameEn, string NameAr,
    string Treatment, decimal Percentage, string? ExemptionReasonCode, bool IsActive);
public sealed record SaveTaxCodeRequest(
    Guid CountryId, string Code, string NameEn, string NameAr,
    string Treatment, decimal Percentage, string? ExemptionReasonCode, bool IsActive = true);

/// <param name="BranchId">Null for the general counter used by every branch without its own.</param>
public sealed record NumberSequenceDto(
    Guid Id, string DocumentType, Guid? BranchId, string Prefix, long NextNumber, byte Padding, string Example, bool IsActive);

/// <summary>Document type and branch are fixed once the counter is created.</summary>
public sealed record SaveNumberSequenceRequest(
    string DocumentType, Guid? BranchId, string Prefix, long NextNumber, byte Padding, bool IsActive = true);

/// <summary>Lets other modules check the codes they store without touching the Core tables.</summary>
public interface ICoreReferenceService
{
    Task<bool> CountryExistsAsync(string code, CancellationToken cancellationToken = default);

    Task<bool> CurrencyExistsAsync(string code, CancellationToken cancellationToken = default);
}
