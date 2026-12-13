using HIS.Infrastructure.Common.Persistence;
using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Practitioners.Infrastructure.Persistence.Repositories;

public class DoctorAttachmentRepository : BaseRepository<DoctorAttachment>, IDoctorAttachmentRepository
{
    public DoctorAttachmentRepository(HISDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DoctorAttachment>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<DoctorAttachment>()
            .Include(da => da.AttachmentType)
            .Where(da => da.DoctorId == doctorId && !da.IsDeleted)
            .ToListAsync(cancellationToken);
    }
}
