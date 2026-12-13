using HIS.Infrastructure.Common.Persistence;
using HIS.Patients.Application.Abstractions;
using HIS.Patients.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Patients.Infrastructure.Persistence.Repositories;

public class PatientAttachmentRepository : BaseRepository<PatientAttachment>, IPatientAttachmentRepository
{
    public PatientAttachmentRepository(HISDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<PatientAttachment>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PatientAttachment>()
            .Include(a => a.AttachmentType)
            .Where(a => a.PatientId == patientId && !a.IsDeleted)
            .ToListAsync(cancellationToken);
    }
}
