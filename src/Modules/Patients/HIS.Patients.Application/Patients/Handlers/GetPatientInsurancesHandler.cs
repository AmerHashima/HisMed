using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Patients.Queries;
using HIS.Patients.Contracts.Patients;
using AutoMapper;
using MediatR;

namespace HIS.Patients.Application.Patients.Handlers;

public class GetPatientInsurancesHandler : IRequestHandler<GetPatientInsurancesQuery, IEnumerable<PatientInsuranceDto>>
{
    private readonly IPatientInsuranceRepository _repository;
    private readonly IMapper _mapper;

    public GetPatientInsurancesHandler(IPatientInsuranceRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PatientInsuranceDto>> Handle(GetPatientInsurancesQuery request, CancellationToken cancellationToken)
    {
        var insurances = await _repository.GetByPatientIdAsync(request.PatientId, cancellationToken);
        return _mapper.Map<IEnumerable<PatientInsuranceDto>>(insurances);
    }
}
