using HIS.Clinical.Contracts.Diagnoses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Diagnoses.Queries
{
    public sealed  record GetDiagnosisListQuery(Guid? EncounterId) :IRequest<IEnumerable<DiagnosisDto>>
    {
    }
}
