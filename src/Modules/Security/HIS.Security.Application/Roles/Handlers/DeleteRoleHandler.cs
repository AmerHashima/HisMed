using HIS.Identity.Contracts;
using HIS.Security.Application.Abstractions;
using HIS.Security.Application.Roles.Commands;
using MediatR;

namespace HIS.Security.Application.Roles.Handlers;

public class DeleteRoleHandler : IRequestHandler<DeleteRoleCommand, bool>
{
    private readonly IRoleRepository _repository;
    private readonly IIdentityReferenceService _users;

    public DeleteRoleHandler(IRoleRepository repository, IIdentityReferenceService users)
    {
        _repository = repository;
        _users = users;
    }

    public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (role == null)
        {
            return false;
        }

        if (role.IsAdministrator)
            throw new InvalidOperationException(SecurityErrors.ReservedRoleName);
        if (await _users.AnyInRoleAsync(request.Id, cancellationToken))
            throw new InvalidOperationException(SecurityErrors.RoleInUse);

        await _repository.DeleteAsync(request.Id, cancellationToken);
        return true;
    }
}