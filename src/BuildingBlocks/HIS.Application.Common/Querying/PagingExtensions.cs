using HIS.Contracts;
using HIS.Contracts.Querying;
using Microsoft.EntityFrameworkCore;

namespace HIS.Application.Common.Querying;

public static class PagingExtensions
{
    private const int MaximumPageSize = 200;

    /// <summary>Counts and reads one page. The query must already be filtered and have a stable order.</summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, PageRequest page, CancellationToken cancellationToken)
    {
        var number = Math.Max(1, page.Page);
        var size = Math.Clamp(page.PageSize, 1, MaximumPageSize);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((number - 1) * size).Take(size).ToListAsync(cancellationToken);
        return PagedResult<T>.Create(items, total, number, size);
    }
}
