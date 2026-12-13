using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.HospitalBranches.Queries;
using HIS.Organization.Contracts.HospitalBranches;
using AutoMapper;
using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Handlers;

public class GetHospitalBranchByIdHandler : IRequestHandler<GetHospitalBranchByIdQuery, HospitalBranchDto?>
{
    private readonly IHospitalBranchRepository _repository;
    private readonly IMapper _mapper;

    public GetHospitalBranchByIdHandler(IHospitalBranchRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<HospitalBranchDto?> Handle(GetHospitalBranchByIdQuery request, CancellationToken cancellationToken)
    {
        var branch = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return branch == null ? null : _mapper.Map<HospitalBranchDto>(branch);
    }
}