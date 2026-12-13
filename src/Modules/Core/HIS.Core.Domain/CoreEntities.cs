using HIS.SharedKernel;

namespace HIS.Core.Domain;

public sealed class Country : AuditableEntity
{
    private Country() { }
    public Country(string code, string? nameEn, string? nameAr, Guid? statusId) =>
        SetValues(code, nameEn, nameAr, statusId);

    public string Code { get; private set; } = string.Empty;
    public string? NameEn { get; private set; }
    public string? NameAr { get; private set; }
    public Guid? StatusId { get; private set; }

    public void Update(string code, string? nameEn, string? nameAr, Guid? statusId) =>
        SetValues(code, nameEn, nameAr, statusId);

    private void SetValues(string code, string? nameEn, string? nameAr, Guid? statusId)
    {
        Code = RequiredCode(code);
        NameEn = Normalize(nameEn);
        NameAr = Normalize(nameAr);
        StatusId = statusId;
    }

    internal static string RequiredCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Code is required.", nameof(value));
        var normalized = value.Trim().ToUpperInvariant();
        if (normalized.Length > 20) throw new ArgumentException("Code cannot exceed 20 characters.", nameof(value));
        return normalized;
    }

    internal static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed class City : AuditableEntity
{
    private City() { }
    public City(Guid countryId, string code, string? nameEn, string? nameAr, Guid? statusId) =>
        SetValues(countryId, code, nameEn, nameAr, statusId);

    public Guid CountryId { get; private set; }
    public Country Country { get; private set; } = null!;
    public string Code { get; private set; } = string.Empty;
    public string? NameEn { get; private set; }
    public string? NameAr { get; private set; }
    public Guid? StatusId { get; private set; }

    public void Update(Guid countryId, string code, string? nameEn, string? nameAr, Guid? statusId) =>
        SetValues(countryId, code, nameEn, nameAr, statusId);

    private void SetValues(Guid countryId, string code, string? nameEn, string? nameAr, Guid? statusId)
    {
        if (countryId == Guid.Empty) throw new ArgumentException("Country is required.", nameof(countryId));
        CountryId = countryId;
        Code = Country.RequiredCode(code);
        NameEn = Country.Normalize(nameEn);
        NameAr = Country.Normalize(nameAr);
        StatusId = statusId;
    }
}

public sealed class Currency : AuditableEntity
{
    private Currency() { }
    public Currency(string code, string nameEn, string? nameAr, string? symbol, byte decimalPlaces, Guid? statusId) =>
        SetValues(code, nameEn, nameAr, symbol, decimalPlaces, statusId);

    public string Code { get; private set; } = string.Empty;
    public string NameEn { get; private set; } = string.Empty;
    public string? NameAr { get; private set; }
    public string? Symbol { get; private set; }
    public byte DecimalPlaces { get; private set; } = 2;
    public Guid? StatusId { get; private set; }

    public void Update(string code, string nameEn, string? nameAr, string? symbol, byte decimalPlaces, Guid? statusId) =>
        SetValues(code, nameEn, nameAr, symbol, decimalPlaces, statusId);

    private void SetValues(string code, string nameEn, string? nameAr, string? symbol, byte decimalPlaces, Guid? statusId)
    {
        Code = Country.RequiredCode(code);
        NameEn = Country.Normalize(nameEn) ?? throw new ArgumentException("English name is required.", nameof(nameEn));
        NameAr = Country.Normalize(nameAr);
        Symbol = Country.Normalize(symbol);
        if (decimalPlaces > 6) throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
        DecimalPlaces = decimalPlaces;
        StatusId = statusId;
    }
}
