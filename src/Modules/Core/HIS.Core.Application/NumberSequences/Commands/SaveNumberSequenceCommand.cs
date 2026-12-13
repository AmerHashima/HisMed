using HIS.Application.Common;
using HIS.Core.Contracts;

namespace HIS.Core.Application.NumberSequences.Commands;

/// <param name="Id">Null to add a new entry.</param>
public sealed record SaveNumberSequenceCommand(Guid? Id, SaveNumberSequenceRequest Request) : ICommand<NumberSequenceDto>;
