using HIS.Clinical.Contracts.Icd110;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Icd110.Queries
{
    public sealed record GetEmrIcd110ListQuery(int? Level, string? CodeId, int? AustCode,int? Sex) : IRequest<IEnumerable<EmrResponseDto>>
    {
    }
}
