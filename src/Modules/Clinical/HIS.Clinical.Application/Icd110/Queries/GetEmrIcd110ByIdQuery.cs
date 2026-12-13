using HIS.Clinical.Contracts.Icd110;
using MediatR;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Icd110.Queries
{
   public sealed record GetEmrIcd110ByIdQuery(Guid Oid):IRequest<EmrResponseDto>
    {
    }
}
