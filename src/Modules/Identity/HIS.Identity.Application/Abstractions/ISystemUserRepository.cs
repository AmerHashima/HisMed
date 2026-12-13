using HIS.Application.Common.Abstractions;
using HIS.Identity.Domain;
namespace HIS.Identity.Application.Abstractions;

public interface ISystemUserRepository : IBaseRepository<SystemUser>
{
    Task<SystemUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<SystemUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> IsUsernameUniqueAsync(string username, Guid? excludeUserId = null, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<SystemUser>> GetActiveUsersAsync(CancellationToken cancellationToken = default);
    //Task<IEnumerable<SystemUser>> GetUsersByRoleAsync(int roleId, CancellationToken cancellationToken = default);
}