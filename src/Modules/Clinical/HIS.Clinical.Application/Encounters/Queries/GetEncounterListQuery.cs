using HIS.Clinical.Contracts.Encounters;
using MediatR;

namespace HIS.Clinical.Application.Encounters.Queries;

public record GetEncounterListQuery(
    Guid? PatientId = null,
    Guid? DoctorId = null
) : IRequest<IEnumerable<EncounterDto>>;