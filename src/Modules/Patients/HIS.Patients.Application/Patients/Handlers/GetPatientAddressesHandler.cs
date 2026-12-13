using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Patients.Queries;
using HIS.Patients.Contracts.Patients;
using AutoMapper;
using MediatR;

namespace HIS.Patients.Application.Patients.Handlers;

public class GetPatientAddressesHandler : IRequestHandler<GetPatientAddressesQuery, IEnumerable<PatientAddressDto>>
{
    private readonly IPatientAddressRepository _repository;
    private readonly IMapper _mapper;

    public GetPatientAddressesHandler(IPatientAddressRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PatientAddressDto>> Handle(GetPatientAddressesQuery request, CancellationToken cancellationToken)
    {
        var addresses = await _repository.GetByPatientIdAsync(request.PatientId, cancellationToken);
        return _mapper.Map<IEnumerable<PatientAddressDto>>(addresses);
    }
}
