using HIS.Application.Common;
using HIS.Core.Contracts;

namespace HIS.Core.Application.TaxCodes.Commands;

/// <param name="Id">Null to add a new entry.</param>
public sealed record SaveTaxCodeCommand(Guid? Id, SaveTaxCodeRequest Request) : ICommand<TaxCodeDto>;
