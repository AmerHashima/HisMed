using HIS.ReferenceData.Contracts.AppLookups;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Commands;

public record CreateAppLookupMasterCommand(CreateAppLookupMasterDto LookupMaster) : IRequest<AppLookupMasterDto>;