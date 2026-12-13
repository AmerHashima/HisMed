using HIS.Identity.Contracts.Auth;
using MediatR;

namespace HIS.Identity.Application.Auth.Commands;

public sealed record ChangePasswordCommand(Guid UserId, Guid? SessionId, ChangePasswordDto Request) : IRequest;
