using HIS.ReferenceData.Contracts.AppLookups;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Queries;

public record GetLookupMasterByIdQuery(Guid Id) : IRequest<AppLookupMasterDto?>;