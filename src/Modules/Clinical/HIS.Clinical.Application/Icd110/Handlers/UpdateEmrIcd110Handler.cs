using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Icd110.Commands;
using HIS.Clinical.Contracts.Icd110;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Icd110.Handlers
{
    public sealed class UpdateEmrIcd110Handler : IRequestHandler<UpdateEmrIcd110Command, EmrResponseDto>
    {
        private readonly IEmrRepository repository;
        private readonly IMapper mapper;

        public UpdateEmrIcd110Handler(IEmrRepository repository,IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        public async Task<EmrResponseDto> Handle(UpdateEmrIcd110Command request, CancellationToken cancellationToken)
        {
            var ExsistingEmr = await repository.GetByIdAsync(request.Emr.Oid,cancellationToken);
            if (ExsistingEmr is null)
            {
                throw new KeyNotFoundException($"Emr with Key {request.Emr.Oid} NotFound");

            }
            mapper.Map(request.Emr, ExsistingEmr);
            await repository.UpdateAsync(ExsistingEmr,cancellationToken);
            return mapper.Map<EmrResponseDto>(ExsistingEmr);
        }
    }
}
