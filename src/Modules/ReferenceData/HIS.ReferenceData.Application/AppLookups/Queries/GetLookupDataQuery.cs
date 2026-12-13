using HIS.Contracts.Querying;
using HIS.ReferenceData.Contracts.AppLookups;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Queries;

public record GetLookupDataQuery(QueryRequest QueryRequest) : IRequest<PagedResult<AppLookupMasterDto>>;