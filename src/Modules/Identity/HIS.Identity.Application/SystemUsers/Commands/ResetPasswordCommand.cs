using HIS.Identity.Contracts.Auth;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Commands;

public sealed record ResetPasswordCommand(Guid UserId, ResetPasswordDto Request) : IRequest;
