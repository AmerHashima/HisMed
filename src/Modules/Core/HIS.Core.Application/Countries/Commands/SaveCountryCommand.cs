using HIS.Application.Common;
using HIS.Core.Contracts;

namespace HIS.Core.Application.Countries.Commands;

/// <param name="Id">Null to add a new entry.</param>
public sealed record SaveCountryCommand(Guid? Id, SaveCountryRequest Request) : ICommand<CountryDto>;
