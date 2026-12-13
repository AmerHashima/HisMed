using HIS.Infrastructure.Common.Persistence;
using HIS.ReferenceData.Contracts;
using HIS.ReferenceData.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.ReferenceData.Infrastructure;

internal sealed class LookupReferenceService(HISDbContext dbContext) : ILookupReferenceService
{
    public async Task<IReadOnlyCollection<LookupValueReference>> GetValuesAsync(
        string lookupCode,
        CancellationToken cancellationToken = default) =>
        await dbContext.Set<AppLookupDetail>()
            .AsNoTracking()
            .Where(detail =>
                !detail.IsDeleted &&
                detail.IsActive &&
                !detail.Master.IsDeleted &&
                detail.Master.LookupCode == lookupCode)
            .OrderBy(detail => detail.SortOrder)
            .ThenBy(detail => detail.ValueCode)
            .Select(detail => new LookupValueReference(
                detail.Oid,
                detail.MasterID,
                detail.ValueCode,
                detail.ValueNameAr,
                detail.ValueNameEn,
                detail.SortOrder,
                detail.IsDefault))
            .ToArrayAsync(cancellationToken);

    public Task<bool> ValueExistsAsync(
        Guid valueId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default) =>
        dbContext.Set<AppLookupDetail>()
            .AsNoTracking()
            .AnyAsync(
                detail => detail.Oid == valueId && !detail.IsDeleted && (includeInactive || detail.IsActive),
                cancellationToken);
}
