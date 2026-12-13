using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Doctors.Commands;
using HIS.Practitioners.Contracts.Doctors;
using HIS.Practitioners.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Handlers;

public class CreateDoctorHandler : IRequestHandler<CreateDoctorCommand, DoctorDto>
{
    private readonly IDoctorRepository _repository;
    private readonly IMapper _mapper;

    public CreateDoctorHandler(IDoctorRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DoctorDto> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(request.Doctor.LicenseNumber) &&
            await _repository.LicenseNumberExistsAsync(request.Doctor.LicenseNumber, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Doctor with license number '{request.Doctor.LicenseNumber}' already exists");
        }

        var doctor = _mapper.Map<Doctor>(request.Doctor);
        var createdDoctor = await _repository.AddAsync(doctor, cancellationToken);

        return _mapper.Map<DoctorDto>(createdDoctor);
    }
}