using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Core.Application.Countries.Queries;
using HIS.Core.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.Countries.Handlers;

internal sealed class GetCountriesHandler(ICoreDbContext db)
    : IRequestHandler<GetCountriesQuery, PagedResult<CountryDto>>
{
    public Task<PagedResult<CountryDto>> Handle(GetCountriesQuery query, CancellationToken cancellationToken)
    {
        var search = query.Page.Search?.Trim();
        return db.Countries.AsNoTracking()
            .Where(item => query.IncludeInactive || item.IsActive)
            .Where(item => string.IsNullOrEmpty(search) ||
                item.Code.Contains(search) || item.NameEn.Contains(search) || item.NameAr.Contains(search))
            .OrderBy(item => item.Code)
            .Select(item => new CountryDto(item.Id, item.Code, item.NameEn, item.NameAr, item.IsActive))
            .ToPagedResultAsync(query.Page, cancellationToken);
    }
}
