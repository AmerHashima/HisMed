using HIS.Identity.Application.Abstractions;
using HIS.Identity.Domain;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Identity.Infrastructure.Persistence.Repositories;

public class SystemUserRepository : BaseRepository<SystemUser>, ISystemUserRepository
{
    public SystemUserRepository(HISDbContext context) : base(context)
    {
    }

    public async Task<SystemUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        // Include Role so the login response carries RoleName (AutoMapper flattens Role.Name)
        return await _context.Set<SystemUser>()
            .Include(x => x.Role)
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.Username == username, cancellationToken);
    }

    public async Task<SystemUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Set<SystemUser>()
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    public async Task<bool> IsUsernameUniqueAsync(string username, Guid? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<SystemUser>().Where(x => !x.IsDeleted && x.Username == username);

        if (excludeUserId.HasValue)
        {
            query = query.Where(x => x.Oid != excludeUserId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<SystemUser>().Where(x => !x.IsDeleted && x.Email == email);

        if (excludeUserId.HasValue)
        {
            query = query.Where(x => x.Oid != excludeUserId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }

    /// <summary>Counts deleted users too, so deleting everyone does not reopen registration.</summary>
    public Task<bool> AnyAsync(CancellationToken cancellationToken = default) => _dbSet.AnyAsync(cancellationToken);

    public async Task<IEnumerable<SystemUser>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<SystemUser>()
            .Where(x => !x.IsDeleted && x.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<SystemUser>> GetUsersByRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<SystemUser>()
            .Where(x => !x.IsDeleted && x.RoleId == roleId)
            .ToListAsync(cancellationToken);
    }
}