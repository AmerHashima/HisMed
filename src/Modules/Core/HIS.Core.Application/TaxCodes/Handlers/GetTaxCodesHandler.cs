using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Core.Application.TaxCodes.Queries;
using HIS.Core.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.TaxCodes.Handlers;

internal sealed class GetTaxCodesHandler(ICoreDbContext db)
    : IRequestHandler<GetTaxCodesQuery, PagedResult<TaxCodeDto>>
{
    public Task<PagedResult<TaxCodeDto>> Handle(GetTaxCodesQuery query, CancellationToken cancellationToken)
    {
        var search = query.Page.Search?.Trim();
        return db.TaxCodes.AsNoTracking()
            .Where(item => query.IncludeInactive || item.IsActive)
            .Where(item => query.CountryId == null || item.CountryId == query.CountryId)
            .Where(item => string.IsNullOrEmpty(search) ||
                item.Code.Contains(search) || item.NameEn.Contains(search) || item.NameAr.Contains(search))
            .OrderBy(item => item.CountryId).ThenBy(item => item.Code)
            .Select(item => new TaxCodeDto(
                item.Id, item.CountryId, item.Code, item.NameEn, item.NameAr,
                item.Treatment.ToString(), item.Percentage, item.ExemptionReasonCode, item.IsActive))
            .ToPagedResultAsync(query.Page, cancellationToken);
    }
}
