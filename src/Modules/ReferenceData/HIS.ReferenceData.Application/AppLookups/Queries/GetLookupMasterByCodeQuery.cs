using HIS.ReferenceData.Contracts.AppLookups;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Queries;

public record GetLookupMasterByCodeQuery(string LookupCode, bool IncludeDetails = true) : IRequest<AppLookupMasterDto?>;