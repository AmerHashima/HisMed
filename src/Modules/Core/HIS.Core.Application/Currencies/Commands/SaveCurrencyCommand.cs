using HIS.Application.Common;
using HIS.Core.Contracts;

namespace HIS.Core.Application.Currencies.Commands;

/// <param name="Id">Null to add a new entry.</param>
public sealed record SaveCurrencyCommand(Guid? Id, SaveCurrencyRequest Request) : ICommand<CurrencyDto>;
