using HIS.Application.Common.Exceptions;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.Auth.Commands;
using HIS.Identity.Contracts.Auth;
using MediatR;

namespace HIS.Identity.Application.Auth.Handlers;

public sealed class RefreshTokenHandler(ISessionService sessions) : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken) =>
        await sessions.RefreshAsync(request.RefreshTokenDto.RefreshToken, cancellationToken)
        ?? throw new UnauthorizedException(IdentityMessages.SessionEnded);
}
