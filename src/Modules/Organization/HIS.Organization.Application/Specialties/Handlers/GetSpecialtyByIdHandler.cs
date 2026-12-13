using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.Specialties.Queries;
using HIS.Organization.Contracts.Specialties;
using AutoMapper;
using MediatR;

namespace HIS.Organization.Application.Specialties.Handlers;

public class GetSpecialtyByIdHandler : IRequestHandler<GetSpecialtyByIdQuery, SpecialtyDto?>
{
    private readonly ISpecialtyRepository _repository;
    private readonly IMapper _mapper;

    public GetSpecialtyByIdHandler(ISpecialtyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SpecialtyDto?> Handle(GetSpecialtyByIdQuery request, CancellationToken cancellationToken)
    {
        var specialty = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return specialty == null ? null : _mapper.Map<SpecialtyDto>(specialty);
    }
}