using MediatR;

namespace HIS.Identity.Application.SystemUsers.Commands;

public record DeleteSystemUserCommand(Guid Id) : IRequest<bool>;