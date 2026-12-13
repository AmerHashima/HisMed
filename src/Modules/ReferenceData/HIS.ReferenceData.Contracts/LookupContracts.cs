namespace HIS.ReferenceData.Contracts;

public sealed record LookupValueReference(
    Guid Id,
    Guid LookupMasterId,
    string Code,
    string NameAr,
    string NameEn,
    int SortOrder,
    bool IsDefault);

public interface ILookupReferenceService
{
    Task<IReadOnlyCollection<LookupValueReference>> GetValuesAsync(
        string lookupCode,
        CancellationToken cancellationToken = default);

    /// <param name="includeInactive">Accept values that were deactivated but not deleted.</param>
    Task<bool> ValueExistsAsync(
        Guid valueId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);
}
