using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Encounters.Commands;
using MediatR;

namespace HIS.Clinical.Application.Encounters.Handlers;

public class DeleteEncounterHandler : IRequestHandler<DeleteEncounterCommand, bool>
{
    private readonly IEncounterRepository _repository;

    public DeleteEncounterHandler(IEncounterRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteEncounterCommand request, CancellationToken cancellationToken)
    {
        var encounter = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (encounter == null)
        {
            return false;
        }

        await _repository.DeleteAsync(request.Id, cancellationToken);
        return true;
    }
}