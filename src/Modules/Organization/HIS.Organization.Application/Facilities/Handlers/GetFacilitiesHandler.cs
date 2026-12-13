using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.Facilities.Queries;
using HIS.Organization.Contracts.Facilities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.Facilities.Handlers;

internal sealed class GetFacilitiesHandler(IOrganizationDbContext db)
    : IRequestHandler<GetFacilitiesQuery, PagedResult<FacilityDto>>
{
    public Task<PagedResult<FacilityDto>> Handle(GetFacilitiesQuery query, CancellationToken cancellationToken)
    {
        var search = query.Page.Search?.Trim();
        return db.Facilities.AsNoTracking()
            .Where(item => query.IncludeInactive || item.IsActive)
            .Where(item => string.IsNullOrEmpty(search) ||
                item.Code.Contains(search) || item.NameEn.Contains(search) || item.NameAr.Contains(search))
            .OrderBy(item => item.Code)
            .Select(item => new FacilityDto(
                item.Id, item.Code, item.NameEn, item.NameAr, item.CommercialRegistrationNumber, item.TaxNumber,
                item.HealthLicenseNumber, item.CountryCode, item.CurrencyCode, item.TimeZoneId, item.IsActive))
            .ToPagedResultAsync(query.Page, cancellationToken);
    }
}
