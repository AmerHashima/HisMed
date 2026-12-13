using HIS.ReferenceData.Application.Abstractions;
using HIS.ReferenceData.Application.AppLookups.Queries;
using HIS.ReferenceData.Contracts.AppLookups;
using AutoMapper;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Handlers;

public class GetLookupMasterByCodeHandler : IRequestHandler<GetLookupMasterByCodeQuery, AppLookupMasterDto?>
{
    private readonly IAppLookupMasterRepository _repository;
    private readonly IMapper _mapper;

    public GetLookupMasterByCodeHandler(IAppLookupMasterRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AppLookupMasterDto?> Handle(GetLookupMasterByCodeQuery request, CancellationToken cancellationToken)
    {
        var lookupMaster = request.IncludeDetails
            ? await _repository.GetByCodeWithDetailsAsync(request.LookupCode, cancellationToken)
            : await _repository.GetByLookupCodeAsync(request.LookupCode, cancellationToken);

        return lookupMaster == null ? null : _mapper.Map<AppLookupMasterDto>(lookupMaster);
    }
}