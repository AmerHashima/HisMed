using HIS.Infrastructure.Common.Persistence;
using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Practitioners.Infrastructure.Persistence.Repositories;

public class DoctorBranchRepository : BaseRepository<DoctorBranch>, IDoctorBranchRepository
{
    public DoctorBranchRepository(HISDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DoctorBranch>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<DoctorBranch>()
            .Include(db => db.Branch)
            .Where(db => db.DoctorId == doctorId && !db.IsDeleted)
            .ToListAsync(cancellationToken);
    }
}
