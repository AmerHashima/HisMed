using HIS.ReferenceData.Contracts.AppLookups;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Queries;

public record GetLookupDetailsByMasterIdQuery(Guid MasterID) : IRequest<IEnumerable<AppLookupDetailDto>>;