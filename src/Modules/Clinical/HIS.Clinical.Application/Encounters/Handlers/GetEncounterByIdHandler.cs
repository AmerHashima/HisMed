using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Encounters.Queries;
using HIS.Clinical.Contracts.Encounters;
using AutoMapper;
using MediatR;

namespace HIS.Clinical.Application.Encounters.Handlers;

public class GetEncounterByIdHandler : IRequestHandler<GetEncounterByIdQuery, EncounterDto?>
{
    private readonly IEncounterRepository _repository;
    private readonly IMapper _mapper;

    public GetEncounterByIdHandler(IEncounterRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<EncounterDto?> Handle(GetEncounterByIdQuery request, CancellationToken cancellationToken)
    {
        var encounter = await _repository.GetEncounterWithDetailsAsync(request.Id, cancellationToken);
        return encounter == null ? null : _mapper.Map<EncounterDto>(encounter);
    }
}