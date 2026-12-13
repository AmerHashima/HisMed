using HIS.Clinical.Contracts.Encounters;
using MediatR;

namespace HIS.Clinical.Application.Encounters.Commands;

public record UpdateEncounterCommand(UpdateEncounterDto Encounter) : IRequest<EncounterDto>;