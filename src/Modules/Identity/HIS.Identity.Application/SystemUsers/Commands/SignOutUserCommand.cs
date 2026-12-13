using MediatR;

namespace HIS.Identity.Application.SystemUsers.Commands;

/// <summary>Ends every session of a user, for example after a lost device.</summary>
public sealed record SignOutUserCommand(Guid UserId) : IRequest;
