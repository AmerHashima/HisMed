using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Doctors.Commands;
using HIS.Practitioners.Contracts.Doctors;
using HIS.Practitioners.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Handlers;

public class CreateDoctorBranchHandler : IRequestHandler<CreateDoctorBranchCommand, DoctorBranchDto>
{
    private readonly IDoctorBranchRepository _repository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public CreateDoctorBranchHandler(
        IDoctorBranchRepository repository,
        IDoctorRepository doctorRepository,
        IMapper mapper)
    {
        _repository = repository;
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<DoctorBranchDto> Handle(CreateDoctorBranchCommand request, CancellationToken cancellationToken)
    {
        var doctor = await _doctorRepository.GetByIdAsync(request.DoctorBranch.DoctorId, cancellationToken);
        if (doctor == null)
            throw new InvalidOperationException($"Doctor with ID '{request.DoctorBranch.DoctorId}' not found");

        var entity = _mapper.Map<DoctorBranch>(request.DoctorBranch);
        var created = await _repository.AddAsync(entity, cancellationToken);

        return _mapper.Map<DoctorBranchDto>(created);
    }
}
