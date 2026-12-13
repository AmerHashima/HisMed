using HIS.Infrastructure.Common.Persistence;
using HIS.Patients.Application.Abstractions;
using HIS.Patients.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Patients.Infrastructure.Persistence.Repositories;

public class PatientContactRepository : BaseRepository<PatientContact>, IPatientContactRepository
{
    public PatientContactRepository(HISDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<PatientContact>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PatientContact>()
            .Include(c => c.Relationship)
            .Where(c => c.PatientId == patientId && !c.IsDeleted)
            .ToListAsync(cancellationToken);
    }
}
