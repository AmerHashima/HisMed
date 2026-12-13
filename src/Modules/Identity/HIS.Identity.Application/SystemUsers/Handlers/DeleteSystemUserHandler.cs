using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.SystemUsers.Commands;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Handlers;

public sealed class DeleteSystemUserHandler(ISystemUserRepository users, ISessionService sessions, IUserAccountGuard guard)
    : IRequestHandler<DeleteSystemUserCommand, bool>
{
    public async Task<bool> Handle(DeleteSystemUserCommand request, CancellationToken cancellationToken)
    {
        if (await users.GetByIdAsync(request.Id, cancellationToken) is not { } user)
            return false;
        if (guard.IsCurrentUser(user.Oid))
            throw new InvalidOperationException(IdentityMessages.CannotDisableOwnAccount);
        await guard.EnsureCanManageRoleAsync(user.RoleId, cancellationToken);

        await users.DeleteAsync(user.Oid, cancellationToken);
        await sessions.RevokeAllAsync(user.Oid, "Account deleted", cancellationToken: cancellationToken);
        return true;
    }
}
