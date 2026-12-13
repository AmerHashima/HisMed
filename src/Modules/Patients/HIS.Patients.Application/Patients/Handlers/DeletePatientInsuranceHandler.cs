using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Patients.Commands;
using MediatR;

namespace HIS.Patients.Application.Patients.Handlers;

public class DeletePatientInsuranceHandler : IRequestHandler<DeletePatientInsuranceCommand, bool>
{
    private readonly IPatientInsuranceRepository _repository;

    public DeletePatientInsuranceHandler(IPatientInsuranceRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeletePatientInsuranceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
            return false;

        await _repository.DeleteAsync(request.Id, cancellationToken);
        return true;
    }
}
