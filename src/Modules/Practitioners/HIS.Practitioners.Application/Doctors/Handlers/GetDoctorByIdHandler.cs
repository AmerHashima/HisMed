using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Doctors.Queries;
using HIS.Practitioners.Contracts.Doctors;
using AutoMapper;
using MediatR;

namespace HIS.Practitioners.Application.Doctors.Handlers;

public class GetDoctorByIdHandler : IRequestHandler<GetDoctorByIdQuery, DoctorDto?>
{
    private readonly IDoctorRepository _repository;
    private readonly IMapper _mapper;

    public GetDoctorByIdHandler(IDoctorRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DoctorDto?> Handle(GetDoctorByIdQuery request, CancellationToken cancellationToken)
    {
        var doctor = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return doctor == null ? null : _mapper.Map<DoctorDto>(doctor);
    }
}