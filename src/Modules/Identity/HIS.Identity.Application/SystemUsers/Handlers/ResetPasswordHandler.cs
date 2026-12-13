using HIS.Application.Common.Exceptions;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.SystemUsers.Commands;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Handlers;

public sealed class ResetPasswordHandler(ISystemUserRepository users, ISessionService sessions, IUserAccountGuard guard)
    : IRequestHandler<ResetPasswordCommand>
{
    public async Task Handle(ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken)
            ?? throw new KeyNotFoundException(IdentityMessages.UserNotFound);
        await guard.EnsureCanManageRoleAsync(user.RoleId, cancellationToken);

        user.SetPassword(command.Request.NewPassword);
        user.Unlock();
        await users.UpdateAsync(user, cancellationToken);
        await sessions.RevokeAllAsync(user.Oid, "Password reset", cancellationToken: cancellationToken);
    }
}
