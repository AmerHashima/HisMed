using AutoMapper;
using HIS.Application.Commands.Prescription;
using HIS.Application.DTOs.Encounter;
using HIS.Application.DTOs.Prescription;
using HIS.Domain.Interfaces;
using MediatR;

namespace HIS.Application.Handlers.Prescription;

public class CreatePrescriptionHandler : IRequestHandler<CreatePrescriptionCommand, PrescriptionDto>
{
    private readonly IEncounterRepository _encounterRepository;
    private readonly IPrescriptionRepository _prescriptionRepository;
    private readonly IMapper _mapper;

    public CreatePrescriptionHandler(IEncounterRepository encounterRepository, IPrescriptionRepository prescriptionRepository, IMapper mapper)
    {
        _encounterRepository = encounterRepository;
        _prescriptionRepository = prescriptionRepository;
        _mapper = mapper;
    }

    public async Task<PrescriptionDto> Handle(CreatePrescriptionCommand request, CancellationToken cancellationToken)
    {
        // Validate encounter exists
        var encounter = await _encounterRepository.GetByIdAsync(request.Prescription.EncounterId, cancellationToken);
        if (encounter == null)
        {
            throw new InvalidOperationException($"Encounter with ID {request.Prescription.EncounterId} not found");
        }

        var prescription = _mapper.Map<Domain.Entities.Prescription>(request.Prescription);

        // Insert the prescription directly. Adding it to encounter.Prescriptions and calling
        // UpdateAsync(encounter) makes EF treat the new row (its Oid is already set) as Modified,
        // so it issues an UPDATE that affects 0 rows and throws DbUpdateConcurrencyException.
        await _prescriptionRepository.AddAsync(prescription, cancellationToken);

        return _mapper.Map<PrescriptionDto>(prescription);
    }
}
