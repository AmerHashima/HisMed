using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Domain;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Infrastructure.Persistence.Repositories
{
    public  class DiagonsisRepository:BaseRepository<Diagnosis>,IDiagonsisRepository
    {
        private readonly HISDbContext context;

        public DiagonsisRepository(HISDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Diagnosis?>> GetDiagnosesByEncounterIdAsync(Guid EncounterId,CancellationToken cancellation=default)   
        {
         return   await context.Set<Diagnosis>().Where(x => x.EncounterId ==EncounterId).ToListAsync(cancellation); 
        }

        
    }
    
}
