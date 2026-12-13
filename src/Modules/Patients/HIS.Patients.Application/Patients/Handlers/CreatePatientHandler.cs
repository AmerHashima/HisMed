using HIS.Core.Contracts;
using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Patients.Commands;
using HIS.Patients.Contracts.Patients;
using HIS.Patients.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Patients.Application.Patients.Handlers;

public class CreatePatientHandler : IRequestHandler<CreatePatientCommand, PatientDto>
{
    private readonly IPatientRepository _repository;
    private readonly IPatientValidationService _validationService;
    private readonly INumberSequenceService _sequences;
    private readonly IMapper _mapper;

    public CreatePatientHandler(
        IPatientRepository repository,
        IPatientValidationService validationService,
        INumberSequenceService sequences,
        IMapper mapper)
    {
        _repository = repository;
        _validationService = validationService;
        _sequences = sequences;
        _mapper = mapper;
    }

    public async Task<PatientDto> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        // Business rule validation
        await _validationService.ValidateCreatePatientBusinessRulesAsync(request.Patient, cancellationToken);

        // Validate identity number uniqueness
        if (await _repository.IdentityNumberExistsAsync(request.Patient.IdentityNumber, cancellationToken))
        {
            throw new InvalidOperationException("Patient with this identity number already exists");
        }

        var mrn = await _sequences.NextFileNumberAsync(_repository, request.Patient.BranchId, cancellationToken);

        // Map and create patient
        var patient = _mapper.Map<Patient>(request.Patient);
        patient.MRN = mrn;

        // Calculate full names (if not set by computed column)
        patient.FullNameAr = $"{patient.FirstNameAr} {patient.MiddleNameAr} {patient.LastNameAr}".Trim().Replace("  ", " ");
        patient.FullNameEn = $"{patient.FirstNameEn} {patient.MiddleNameEn} {patient.LastNameEn}".Trim().Replace("  ", " ");

        var createdPatient = await _repository.AddAsync(patient, cancellationToken);

        return _mapper.Map<PatientDto>(createdPatient);
    }
}
