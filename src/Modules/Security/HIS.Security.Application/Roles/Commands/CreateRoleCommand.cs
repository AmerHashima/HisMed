using HIS.Security.Contracts.Roles;
using MediatR;

namespace HIS.Security.Application.Roles.Commands;

public record CreateRoleCommand(CreateRoleDto Role) : IRequest<RoleDto>;