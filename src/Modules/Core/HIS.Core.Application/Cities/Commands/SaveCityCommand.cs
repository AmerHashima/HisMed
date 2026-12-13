using HIS.Application.Common;
using HIS.Core.Contracts;

namespace HIS.Core.Application.Cities.Commands;

/// <param name="Id">Null to add a new entry.</param>
public sealed record SaveCityCommand(Guid? Id, SaveCityRequest Request) : ICommand<CityDto>;
