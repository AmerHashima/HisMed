using HIS.Infrastructure.Common.Persistence;
using HIS.Security.Application.Abstractions;
using HIS.Security.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Security.Infrastructure.Persistence.Repositories;

public class RoleRepository : BaseRepository<Role>, IRoleRepository
{
    public RoleRepository(HISDbContext context) : base(context)
    {
    }

    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Role>()
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
    }

    public async Task<bool> RoleNameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Role>().Where(x => !x.IsDeleted && x.Name == name);
        
        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Oid != excludeId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }
}