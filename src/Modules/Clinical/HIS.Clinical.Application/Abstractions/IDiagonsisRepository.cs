using HIS.Application.Common.Abstractions;
using HIS.Clinical.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Abstractions
{
     public  interface IDiagonsisRepository:IBaseRepository<Diagnosis>
    {
        Task<IEnumerable<Diagnosis?>> GetDiagnosesByEncounterIdAsync(Guid EncounterId, CancellationToken cancellation = default);
        
    }
}
