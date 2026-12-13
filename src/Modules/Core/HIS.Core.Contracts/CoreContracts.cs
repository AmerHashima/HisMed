namespace HIS.Core.Contracts;

public sealed record CountryDto(Guid Id, string Code, string? NameEn, string? NameAr, Guid? StatusId);
public sealed record SaveCountryRequest(string Code, string? NameEn, string? NameAr, Guid? StatusId);
public sealed record CityDto(Guid Id, Guid CountryId, string Code, string? NameEn, string? NameAr, Guid? StatusId);
public sealed record SaveCityRequest(Guid CountryId, string Code, string? NameEn, string? NameAr, Guid? StatusId);
public sealed record CurrencyDto(Guid Id, string Code, string NameEn, string? NameAr, string? Symbol, byte DecimalPlaces, Guid? StatusId);
public sealed record SaveCurrencyRequest(string Code, string NameEn, string? NameAr, string? Symbol, byte DecimalPlaces, Guid? StatusId);

// Core owns shared reference data; this alias keeps module consumers independent of its storage.
public interface ICoreLookupReferenceService : HIS.ReferenceData.Contracts.ILookupReferenceService;
