using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Icd110.Commands;
using HIS.Clinical.Contracts.Icd110;
using HIS.Clinical.Domain;
using AutoMapper;
using MediatR;

namespace HIS.Clinical.Application.Icd110.Handlers
{
    public sealed class CreateEmrIcd110Handler : IRequestHandler<CreateEmrIcd110Command, EmrResponseDto>
    {
        private readonly IEmrRepository repository;
        private readonly IMapper mapper;

        public CreateEmrIcd110Handler(IEmrRepository repository,IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        public async Task<EmrResponseDto> Handle(CreateEmrIcd110Command request, CancellationToken cancellationToken)
        {
            var emr = mapper.Map<emr_icd110>(request.Emr);
            await repository.AddAsync(emr,cancellationToken);
            return mapper.Map<EmrResponseDto>(emr);
        }
    }
}
