using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.HospitalBranches.Commands;
using MediatR;

namespace HIS.Organization.Application.HospitalBranches.Handlers;

public class DeleteHospitalBranchHandler : IRequestHandler<DeleteHospitalBranchCommand, bool>
{
    private readonly IHospitalBranchRepository _repository;

    public DeleteHospitalBranchHandler(IHospitalBranchRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteHospitalBranchCommand request, CancellationToken cancellationToken)
    {
        var branch = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (branch == null)
        {
            return false;
        }

        await _repository.DeleteAsync(request.Id, cancellationToken);
        return true;
    }
}