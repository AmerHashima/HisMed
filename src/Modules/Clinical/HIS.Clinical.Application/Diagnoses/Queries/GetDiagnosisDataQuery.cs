using HIS.Clinical.Contracts.Diagnoses;
using HIS.Contracts.Querying;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Diagnoses.Queries
{
    public sealed record GetDiagnosisDataQuery(QueryRequest QueryRequest):IRequest<PagedResult<DiagnosisDto>>
    {
    }
}
