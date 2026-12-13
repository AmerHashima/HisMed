using MediatR;

namespace HIS.Identity.Application.Auth.Commands;

public sealed record LogoutCommand(Guid UserId, Guid SessionId) : IRequest;
