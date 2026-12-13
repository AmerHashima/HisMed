using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Organization.Contracts.Facilities;
using MediatR;

namespace HIS.Organization.Application.Facilities.Queries;

public sealed record GetFacilitiesQuery(PageRequest Page, bool IncludeInactive) : IRequest<PagedResult<FacilityDto>>;
