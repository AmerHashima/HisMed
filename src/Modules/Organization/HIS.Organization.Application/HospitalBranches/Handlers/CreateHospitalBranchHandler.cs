using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.HospitalBranches.Commands;
using HIS.Organization.Contracts.HospitalBranches;
using HIS.Organization.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Handlers;

public class CreateHospitalBranchHandler : IRequestHandler<CreateHospitalBranchCommand, HospitalBranchDto>
{
    private readonly IHospitalBranchRepository _repository;
    private readonly IMapper _mapper;

    public CreateHospitalBranchHandler(IHospitalBranchRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<HospitalBranchDto> Handle(CreateHospitalBranchCommand request, CancellationToken cancellationToken)
    {
        // Check if branch code already exists
        if (await _repository.BranchCodeExistsAsync(request.HospitalBranch.Code, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Branch with code '{request.HospitalBranch.Code}' already exists");
        }

        var branch = _mapper.Map<HospitalBranch>(request.HospitalBranch);
        var createdBranch = await _repository.AddAsync(branch, cancellationToken);
        
        return _mapper.Map<HospitalBranchDto>(createdBranch);
    }
}