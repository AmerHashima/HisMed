using HIS.Clinical.Contracts.Icd110;
using HIS.Contracts.Querying;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Icd110.Queries
{
    public sealed record GetEmrIcd110DataQuery(QueryRequest QueryRequest) :IRequest<PagedResult<EmrResponseDto>>
    {
    }
}
