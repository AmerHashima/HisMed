using HIS.Clinical.Contracts.Encounters;
using MediatR;

namespace HIS.Clinical.Application.Encounters.Queries;

public record GetEncounterByIdQuery(Guid Id) : IRequest<EncounterDto?>;