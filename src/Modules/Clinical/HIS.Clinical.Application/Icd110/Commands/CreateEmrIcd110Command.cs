using HIS.Clinical.Contracts.Icd110;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Icd110.Commands
{
    public sealed record CreateEmrIcd110Command(CreateEmr_icd110Dto Emr):IRequest<EmrResponseDto>
    {
    }
}
