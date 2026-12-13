using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.SystemUsers.Commands;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Handlers;

public sealed class SignOutUserHandler(ISystemUserRepository users, ISessionService sessions, IUserAccountGuard guard)
    : IRequestHandler<SignOutUserCommand>
{
    public async Task Handle(SignOutUserCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken)
            ?? throw new KeyNotFoundException(IdentityMessages.UserNotFound);
        await guard.EnsureCanManageRoleAsync(user.RoleId, cancellationToken);
        await sessions.RevokeAllAsync(user.Oid, "Signed out by administrator", cancellationToken: cancellationToken);
    }
}
