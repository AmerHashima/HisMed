using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Diagnoses.Commands;
using HIS.Clinical.Contracts.Diagnoses;
using HIS.Clinical.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Clinical.Application.Diagnoses.Handlers;

public class CreateDiagnosisHandler : IRequestHandler<CreateDiagnosisCommand, DiagnosisDto>
{
    private readonly IEncounterRepository _encounterRepository;
    private readonly IMapper _mapper;
    private readonly IDiagonsisRepository _diagonsisRepository;

    public CreateDiagnosisHandler(IEncounterRepository encounterRepository, IMapper mapper,IDiagonsisRepository diagonsisRepository)
    {
        _encounterRepository = encounterRepository;
        _mapper = mapper;
        _diagonsisRepository = diagonsisRepository;
    }

    public async Task<DiagnosisDto> Handle(CreateDiagnosisCommand request, CancellationToken cancellationToken)
    {
        // Validate encounter exists
        var encounter = await _encounterRepository.GetByIdAsync(request.Diagnosis.EncounterId, cancellationToken);
        if (encounter == null)
        {
            throw new InvalidOperationException($"Encounter with ID {request.Diagnosis.EncounterId} not found");
        }

        var diagnosis = _mapper.Map<Diagnosis>(request.Diagnosis);
        
        // Add diagnosis to encounter (assuming you have a collection)
        if (encounter.Diagnoses == null)
        {
            encounter.Diagnoses = new List<Diagnosis>();
        }
        //encounter.Diagnoses.Add(diagnosis);
        await _diagonsisRepository.AddAsync(diagnosis);

        //await _encounterRepository.UpdateAsync(encounter, cancellationToken);   // Concurrency Conflicts

        return _mapper.Map<DiagnosisDto>(diagnosis);
    }
}