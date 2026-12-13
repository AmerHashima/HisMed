using HIS.ReferenceData.Application.Abstractions;
using HIS.ReferenceData.Application.AppLookups.Commands;
using HIS.ReferenceData.Contracts.AppLookups;
using HIS.ReferenceData.Domain;
using AutoMapper;
using MediatR;

namespace HIS.ReferenceData.Application.AppLookups.Handlers;

public class CreateAppLookupMasterHandler : IRequestHandler<CreateAppLookupMasterCommand, AppLookupMasterDto>
{
    private readonly IAppLookupMasterRepository _repository;
    private readonly IMapper _mapper;

    public CreateAppLookupMasterHandler(IAppLookupMasterRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AppLookupMasterDto> Handle(CreateAppLookupMasterCommand request, CancellationToken cancellationToken)
    {
        // Check if lookup code already exists
        if (await _repository.LookupCodeExistsAsync(request.LookupMaster.LookupCode, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Lookup code '{request.LookupMaster.LookupCode}' already exists");
        }

        var lookupMaster = _mapper.Map<AppLookupMaster>(request.LookupMaster);
        var createdLookupMaster = await _repository.AddAsync(lookupMaster, cancellationToken);
        
        return _mapper.Map<AppLookupMasterDto>(createdLookupMaster);
    }
}