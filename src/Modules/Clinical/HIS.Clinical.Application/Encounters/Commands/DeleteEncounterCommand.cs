using MediatR;

namespace HIS.Clinical.Application.Encounters.Commands;

public record DeleteEncounterCommand(Guid Id) : IRequest<bool>;