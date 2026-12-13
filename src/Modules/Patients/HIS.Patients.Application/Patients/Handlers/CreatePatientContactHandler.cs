using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Patients.Commands;
using HIS.Patients.Contracts.Patients;
using HIS.Patients.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Patients.Application.Patients.Handlers;

public class CreatePatientContactHandler : IRequestHandler<CreatePatientContactCommand, PatientContactDto>
{
    private readonly IPatientContactRepository _repository;
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public CreatePatientContactHandler(
        IPatientContactRepository repository,
        IPatientRepository patientRepository,
        IMapper mapper)
    {
        _repository = repository;
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<PatientContactDto> Handle(CreatePatientContactCommand request, CancellationToken cancellationToken)
    {
        var patient = await _patientRepository.GetByIdAsync(request.Contact.PatientId, cancellationToken);
        if (patient == null)
            throw new InvalidOperationException($"Patient with ID '{request.Contact.PatientId}' not found");

        var entity = _mapper.Map<PatientContact>(request.Contact);
        var created = await _repository.AddAsync(entity, cancellationToken);

        return _mapper.Map<PatientContactDto>(created);
    }
}
