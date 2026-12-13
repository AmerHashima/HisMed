using HIS.Security.Application.Abstractions;
using HIS.Security.Contracts;

namespace HIS.Security.Infrastructure.Services;

internal sealed class RoleReferenceService(IRoleRepository repository) : IRoleReferenceService
{
    public Task<bool> ExistsAsync(Guid roleId, CancellationToken cancellationToken = default) =>
        repository.ExistsAsync(roleId, cancellationToken);
}
