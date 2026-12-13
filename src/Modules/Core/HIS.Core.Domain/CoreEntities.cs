using HIS.SharedKernel;

namespace HIS.Core.Domain;

/// <summary>A list entry with a code and a name in both languages. Entries in use are deactivated, never deleted.</summary>
public abstract class CoreListEntity : AuditableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string NameEn { get; private set; } = string.Empty;
    public string NameAr { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    protected void SetBasics(string code, string nameEn, string nameAr, bool isActive)
    {
        Code = Required(code, nameof(code)).ToUpperInvariant();
        NameEn = Required(nameEn, nameof(nameEn));
        NameAr = Required(nameAr, nameof(nameAr));
        IsActive = isActive;
    }

    private static string Required(string value, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
        return value.Trim();
    }
}

public sealed class Country : CoreListEntity
{
    private Country() { }

    public Country(string code, string nameEn, string nameAr, bool isActive = true) =>
        Update(code, nameEn, nameAr, isActive);

    public void Update(string code, string nameEn, string nameAr, bool isActive) =>
        SetBasics(code, nameEn, nameAr, isActive);
}

public sealed class City : CoreListEntity
{
    private City() { }

    public City(Guid countryId, string code, string nameEn, string nameAr, bool isActive = true) =>
        Update(countryId, code, nameEn, nameAr, isActive);

    public Guid CountryId { get; private set; }

    public void Update(Guid countryId, string code, string nameEn, string nameAr, bool isActive)
    {
        CountryId = countryId;
        SetBasics(code, nameEn, nameAr, isActive);
    }
}

public sealed class Currency : CoreListEntity
{
    private Currency() { }

    public Currency(string code, string nameEn, string nameAr, string? symbol, byte decimalPlaces, bool isActive = true) =>
        Update(code, nameEn, nameAr, symbol, decimalPlaces, isActive);

    public string? Symbol { get; private set; }
    public byte DecimalPlaces { get; private set; }

    public void Update(string code, string nameEn, string nameAr, string? symbol, byte decimalPlaces, bool isActive)
    {
        SetBasics(code, nameEn, nameAr, isActive);
        Symbol = string.IsNullOrWhiteSpace(symbol) ? null : symbol.Trim();
        DecimalPlaces = decimalPlaces;
    }
}

public enum TaxTreatment
{
    Standard = 1,
    ZeroRated = 2,
    Exempt = 3
}

/// <summary>
/// How a service is taxed in one country. Zero rated and exempt both charge nothing but are reported
/// differently on electronic invoices, which is why the treatment is stored and not derived from the rate.
/// </summary>
public sealed class TaxCode : CoreListEntity
{
    private TaxCode() { }

    public TaxCode(
        Guid countryId, string code, string nameEn, string nameAr,
        TaxTreatment treatment, decimal percentage, string? exemptionReasonCode, bool isActive = true) =>
        Update(countryId, code, nameEn, nameAr, treatment, percentage, exemptionReasonCode, isActive);

    public Guid CountryId { get; private set; }
    public TaxTreatment Treatment { get; private set; }
    public decimal Percentage { get; private set; }

    /// <summary>The authority's code for why no tax is charged, printed on the electronic invoice.</summary>
    public string? ExemptionReasonCode { get; private set; }

    public static bool IsValidPercentage(TaxTreatment treatment, decimal percentage) =>
        treatment == TaxTreatment.Standard ? percentage is > 0 and <= 100 : percentage == 0;

    public void Update(
        Guid countryId, string code, string nameEn, string nameAr,
        TaxTreatment treatment, decimal percentage, string? exemptionReasonCode, bool isActive)
    {
        if (!IsValidPercentage(treatment, percentage))
            throw new ArgumentOutOfRangeException(nameof(percentage));

        SetBasics(code, nameEn, nameAr, isActive);
        CountryId = countryId;
        Treatment = treatment;
        Percentage = percentage;
        ExemptionReasonCode = string.IsNullOrWhiteSpace(exemptionReasonCode) ? null : exemptionReasonCode.Trim();
    }
}

/// <summary>
/// The counter behind a document number. A branch may have its own; otherwise it uses the general one
/// (no branch). Numbers are taken with a single UPDATE in the database, never through this class.
/// </summary>
public sealed class NumberSequence : AuditableEntity
{
    private NumberSequence() { }

    public NumberSequence(string documentType, Guid? branchId, string prefix, long nextNumber, byte padding, bool isActive = true)
    {
        DocumentType = documentType;
        BranchId = branchId;
        Update(prefix, nextNumber, padding, isActive);
    }

    public string DocumentType { get; private set; } = string.Empty;
    public Guid? BranchId { get; private set; }
    public string Prefix { get; private set; } = string.Empty;
    public long NextNumber { get; private set; }
    public byte Padding { get; private set; }
    public bool IsActive { get; private set; }

    /// <summary>The counter only moves forward: going back would issue a number twice.</summary>
    public void Update(string prefix, long nextNumber, byte padding, bool isActive)
    {
        if (nextNumber < Math.Max(1, NextNumber))
            throw new ArgumentOutOfRangeException(nameof(nextNumber));

        Prefix = prefix.Trim().ToUpperInvariant();
        NextNumber = nextNumber;
        Padding = padding;
        IsActive = isActive;
    }

    public static string Format(string prefix, long number, byte padding) =>
        prefix + number.ToString().PadLeft(padding, '0');
}
