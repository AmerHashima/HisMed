using HIS.Application.Common.Abstractions;
using HIS.Security.Domain;
namespace HIS.Security.Application.Abstractions;

public interface IRoleRepository : IBaseRepository<Role>
{
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> RoleNameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}