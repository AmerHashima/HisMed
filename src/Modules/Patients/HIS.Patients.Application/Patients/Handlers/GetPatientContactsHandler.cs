using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Patients.Queries;
using HIS.Patients.Contracts.Patients;
using AutoMapper;
using MediatR;

namespace HIS.Patients.Application.Patients.Handlers;

public class GetPatientContactsHandler : IRequestHandler<GetPatientContactsQuery, IEnumerable<PatientContactDto>>
{
    private readonly IPatientContactRepository _repository;
    private readonly IMapper _mapper;

    public GetPatientContactsHandler(IPatientContactRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PatientContactDto>> Handle(GetPatientContactsQuery request, CancellationToken cancellationToken)
    {
        var contacts = await _repository.GetByPatientIdAsync(request.PatientId, cancellationToken);
        return _mapper.Map<IEnumerable<PatientContactDto>>(contacts);
    }
}
