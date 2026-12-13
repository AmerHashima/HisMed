using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Core.Contracts;
using MediatR;

namespace HIS.Core.Application.Countries.Queries;

public sealed record GetCountriesQuery(PageRequest Page, bool IncludeInactive) : IRequest<PagedResult<CountryDto>>;
