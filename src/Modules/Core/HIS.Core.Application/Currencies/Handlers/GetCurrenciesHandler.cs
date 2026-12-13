using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Core.Application.Currencies.Queries;
using HIS.Core.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.Currencies.Handlers;

internal sealed class GetCurrenciesHandler(ICoreDbContext db)
    : IRequestHandler<GetCurrenciesQuery, PagedResult<CurrencyDto>>
{
    public Task<PagedResult<CurrencyDto>> Handle(GetCurrenciesQuery query, CancellationToken cancellationToken)
    {
        var search = query.Page.Search?.Trim();
        return db.Currencies.AsNoTracking()
            .Where(item => query.IncludeInactive || item.IsActive)
            .Where(item => string.IsNullOrEmpty(search) ||
                item.Code.Contains(search) || item.NameEn.Contains(search) || item.NameAr.Contains(search))
            .OrderBy(item => item.Code)
            .Select(item => new CurrencyDto(
                item.Id, item.Code, item.NameEn, item.NameAr, item.Symbol, item.DecimalPlaces, item.IsActive))
            .ToPagedResultAsync(query.Page, cancellationToken);
    }
}
