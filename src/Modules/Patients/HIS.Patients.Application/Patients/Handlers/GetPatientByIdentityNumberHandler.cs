using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Patients.Queries;
using HIS.Patients.Contracts.Patients;
using AutoMapper;
using MediatR;

namespace HIS.Patients.Application.Patients.Handlers;

public class GetPatientByIdentityNumberHandler : IRequestHandler<GetPatientByIdentityNumberQuery, PatientDto?>
{
    private readonly IPatientRepository _repository;
    private readonly IMapper _mapper;

    public GetPatientByIdentityNumberHandler(IPatientRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PatientDto?> Handle(GetPatientByIdentityNumberQuery request, CancellationToken cancellationToken)
    {
        var patient = await _repository.GetByIdentityNumberAsync(request.IdentityNumber, cancellationToken);
        return patient == null ? null : _mapper.Map<PatientDto>(patient);
    }
}