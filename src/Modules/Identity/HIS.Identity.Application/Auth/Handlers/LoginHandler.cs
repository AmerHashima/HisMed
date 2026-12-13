using HIS.Application.Common.Exceptions;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.Auth.Commands;
using HIS.Identity.Contracts.Auth;
using MediatR;

namespace HIS.Identity.Application.Auth.Handlers;

public sealed class LoginHandler(ISystemUserRepository users, ISessionService sessions)
    : IRequestHandler<LoginCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByUsernameAsync(request.LoginDto.Username, cancellationToken);
        if (user is not { IsActive: true })
            throw new UnauthorizedException(IdentityMessages.InvalidCredentials);

        var now = DateTime.UtcNow;
        if (user.IsLockedOut(now))
            throw new UnauthorizedException(IdentityMessages.AccountLocked);

        if (!user.VerifyPassword(request.LoginDto.Password))
        {
            user.RecordFailedLogin(now);
            await users.UpdateAsync(user, cancellationToken);
            throw new UnauthorizedException(user.IsLockedOut(now)
                ? IdentityMessages.AccountLocked
                : IdentityMessages.InvalidCredentials);
        }

        if (user.HasLegacyPasswordHash())
            user.SetPassword(request.LoginDto.Password);
        user.RecordSuccessfulLogin(now);
        await users.UpdateAsync(user, cancellationToken);

        return await sessions.OpenAsync(user, cancellationToken);
    }
}
