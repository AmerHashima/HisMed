using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Doctors.Commands;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Handlers;

public class DeleteDoctorBranchHandler : IRequestHandler<DeleteDoctorBranchCommand, bool>
{
    private readonly IDoctorBranchRepository _repository;

    public DeleteDoctorBranchHandler(IDoctorBranchRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteDoctorBranchCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
            return false;

        await _repository.DeleteAsync(request.Id, cancellationToken);
        return true;
    }
}
