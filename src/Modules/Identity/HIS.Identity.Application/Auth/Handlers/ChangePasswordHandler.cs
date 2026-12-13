using HIS.Application.Common.Exceptions;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.Auth.Commands;
using MediatR;

namespace HIS.Identity.Application.Auth.Handlers;

public sealed class ChangePasswordHandler(ISystemUserRepository users, ISessionService sessions)
    : IRequestHandler<ChangePasswordCommand>
{
    public async Task Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken)
            ?? throw new UnauthorizedException(IdentityMessages.SessionEnded);

        // Counted like a login, so an unlocked computer cannot be used to guess the password.
        var now = DateTime.UtcNow;
        if (user.IsLockedOut(now))
            throw new InvalidOperationException(IdentityMessages.AccountLocked);
        if (!user.VerifyPassword(command.Request.CurrentPassword))
        {
            user.RecordFailedLogin(now);
            await users.UpdateAsync(user, cancellationToken);
            throw new InvalidOperationException(IdentityMessages.CurrentPasswordWrong);
        }

        user.SetPassword(command.Request.NewPassword);
        user.Unlock();
        await users.UpdateAsync(user, cancellationToken);
        await sessions.RevokeAllAsync(user.Oid, "Password changed", command.SessionId, cancellationToken);
    }
}
