using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Core.Contracts;
using MediatR;

namespace HIS.Core.Application.TaxCodes.Queries;

public sealed record GetTaxCodesQuery(PageRequest Page, bool IncludeInactive, Guid? CountryId) : IRequest<PagedResult<TaxCodeDto>>;
