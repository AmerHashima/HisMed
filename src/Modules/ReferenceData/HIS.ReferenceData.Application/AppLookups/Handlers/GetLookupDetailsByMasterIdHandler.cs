using HIS.ReferenceData.Application.Abstractions;
using HIS.ReferenceData.Application.AppLookups.Queries;
using HIS.ReferenceData.Contracts.AppLookups;
using AutoMapper;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Handlers;

public class GetLookupDetailsByMasterIdHandler : IRequestHandler<GetLookupDetailsByMasterIdQuery, IEnumerable<AppLookupDetailDto>>
{
    private readonly IAppLookupDetailRepository _repository;
    private readonly IMapper _mapper;

    public GetLookupDetailsByMasterIdHandler(IAppLookupDetailRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AppLookupDetailDto>> Handle(GetLookupDetailsByMasterIdQuery request, CancellationToken cancellationToken)
    {
        var details = await _repository.GetOrderedByMasterIdAsync(request.MasterID, cancellationToken);
        return _mapper.Map<IEnumerable<AppLookupDetailDto>>(details);
    }
}
