using HIS.ReferenceData.Application.Abstractions;
using HIS.ReferenceData.Application.AppLookups.Queries;
using HIS.ReferenceData.Contracts.AppLookups;
using AutoMapper;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Handlers;

public class GetLookupMasterByIdHandler : IRequestHandler<GetLookupMasterByIdQuery, AppLookupMasterDto?>
{
    private readonly IAppLookupMasterRepository _repository;
    private readonly IMapper _mapper;

    public GetLookupMasterByIdHandler(IAppLookupMasterRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AppLookupMasterDto?> Handle(GetLookupMasterByIdQuery request, CancellationToken cancellationToken)
    {
        var master = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return master != null ? _mapper.Map<AppLookupMasterDto>(master) : null;
    }
}
