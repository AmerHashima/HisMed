using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.Auth.Commands;
using MediatR;

namespace HIS.Identity.Application.Auth.Handlers;

public sealed class LogoutHandler(ISessionService sessions) : IRequestHandler<LogoutCommand>
{
    public Task Handle(LogoutCommand request, CancellationToken cancellationToken) =>
        sessions.RevokeAsync(request.UserId, request.SessionId, "Logout", cancellationToken);
}
