using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Core.Contracts;
using MediatR;

namespace HIS.Core.Application.Cities.Queries;

public sealed record GetCitiesQuery(PageRequest Page, bool IncludeInactive, Guid? CountryId) : IRequest<PagedResult<CityDto>>;
