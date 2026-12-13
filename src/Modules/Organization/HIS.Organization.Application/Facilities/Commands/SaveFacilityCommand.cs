using HIS.Application.Common;
using HIS.Organization.Contracts.Facilities;

namespace HIS.Organization.Application.Facilities.Commands;

/// <param name="Id">Null to add a new facility.</param>
public sealed record SaveFacilityCommand(Guid? Id, SaveFacilityRequest Request) : ICommand<FacilityDto>;
