using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Encounters.Commands;
using HIS.Clinical.Contracts.Encounters;
using HIS.Clinical.Domain;
using HIS.Patients.Contracts;
using HIS.Practitioners.Contracts;
using AutoMapper;
using MediatR;

namespace HIS.Clinical.Application.Encounters.Handlers;

public class CreateEncounterHandler : IRequestHandler<CreateEncounterCommand, EncounterDto>
{
    private readonly IEncounterRepository _repository;
    private readonly IPatientReferenceService _patients;
    private readonly IPractitionerReferenceService _practitioners;
    private readonly IMapper _mapper;

    public CreateEncounterHandler(
        IEncounterRepository repository,
        IPatientReferenceService patients,
        IPractitionerReferenceService practitioners,
        IMapper mapper)
    {
        _repository = repository;
        _patients = patients;
        _practitioners = practitioners;
        _mapper = mapper;
    }

    public async Task<EncounterDto> Handle(CreateEncounterCommand request, CancellationToken cancellationToken)
    {
        // Validate patient exists
        if (!await _patients.ExistsAsync(request.Encounter.PatientId, cancellationToken))
        {
            throw new InvalidOperationException($"Patient with ID {request.Encounter.PatientId} not found");
        }

        // Validate doctor exists
        if (!await _practitioners.ExistsAsync(request.Encounter.DoctorId, cancellationToken))
        {
            throw new InvalidOperationException($"Doctor with ID {request.Encounter.DoctorId} not found");
        }

        var encounter = _mapper.Map<Encounter>(request.Encounter);
        var createdEncounter = await _repository.AddAsync(encounter, cancellationToken);

        // Patients and Practitioners are only referenced by id, so load the names for the response.
        var encounterWithDetails = await _repository.GetEncounterWithDetailsAsync(createdEncounter.Oid, cancellationToken);

        return _mapper.Map<EncounterDto>(encounterWithDetails);
    }
}