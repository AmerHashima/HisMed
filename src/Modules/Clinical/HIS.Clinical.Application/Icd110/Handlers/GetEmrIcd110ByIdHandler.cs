using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Icd110.Queries;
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
    public sealed class GetEmrIcd110ByIdHandler : IRequestHandler<GetEmrIcd110ByIdQuery, EmrResponseDto>
    {
        private readonly IEmrRepository repository;
        private readonly IMapper mapper;

        public GetEmrIcd110ByIdHandler(IEmrRepository repository,IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        public async Task<EmrResponseDto> Handle(GetEmrIcd110ByIdQuery request, CancellationToken cancellationToken)
        {
            var emr = await repository.GetByIdAsync(request.Oid, cancellationToken);

            return emr == null ? null : mapper.Map<EmrResponseDto>(emr);
        }
    }
}
