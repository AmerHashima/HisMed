using HIS.Contracts.Querying;
using HIS.Organization.Contracts.Specialties;
using MediatR;

namespace HIS.Organization.Application.Specialties.Queries;

public record GetSpecialtyDataQuery(QueryRequest QueryRequest) : IRequest<PagedResult<SpecialtyDto>>;