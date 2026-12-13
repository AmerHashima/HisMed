using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Diagnoses.Commands
{
    public sealed  record DeleteDiagnosisCommand(Guid Oid):IRequest<bool>
    {
    }
}
