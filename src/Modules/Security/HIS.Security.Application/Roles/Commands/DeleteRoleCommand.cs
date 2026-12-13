using MediatR;

namespace HIS.Security.Application.Roles.Commands;

public record DeleteRoleCommand(Guid Id) : IRequest<bool>;