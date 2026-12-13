using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Core.Application.Cities.Queries;
using HIS.Core.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.Cities.Handlers;

internal sealed class GetCitiesHandler(ICoreDbContext db)
    : IRequestHandler<GetCitiesQuery, PagedResult<CityDto>>
{
    public Task<PagedResult<CityDto>> Handle(GetCitiesQuery query, CancellationToken cancellationToken)
    {
        var search = query.Page.Search?.Trim();
        return db.Cities.AsNoTracking()
            .Where(item => query.IncludeInactive || item.IsActive)
            .Where(item => query.CountryId == null || item.CountryId == query.CountryId)
            .Where(item => string.IsNullOrEmpty(search) ||
                item.Code.Contains(search) || item.NameEn.Contains(search) || item.NameAr.Contains(search))
            .OrderBy(item => item.CountryId).ThenBy(item => item.Code)
            .Select(item => new CityDto(
                item.Id, item.CountryId, item.Code, item.NameEn, item.NameAr, item.IsActive))
            .ToPagedResultAsync(query.Page, cancellationToken);
    }
}
