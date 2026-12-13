using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Encounters.Queries;
using HIS.Clinical.Contracts.Encounters;
using HIS.Clinical.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Clinical.Application.Encounters.Handlers;

public class GetEncounterListHandler : IRequestHandler<GetEncounterListQuery, IEnumerable<EncounterDto>>
{
    private readonly IEncounterRepository _repository;
    private readonly IMapper _mapper;

    public GetEncounterListHandler(IEncounterRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<EncounterDto>> Handle(GetEncounterListQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<Encounter> encounters;

        if (request.PatientId.HasValue)
        {
            encounters = await _repository.GetEncountersByPatientAsync(request.PatientId.Value, cancellationToken);
        }
        else if (request.DoctorId.HasValue)
        {
            encounters = await _repository.GetEncountersByDoctorAsync(request.DoctorId.Value, cancellationToken);
        }
        else
        {
            encounters = await _repository.GetAllAsync(cancellationToken);
        }

        return _mapper.Map<IEnumerable<EncounterDto>>(encounters);
    }
}