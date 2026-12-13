using HIS.Security.Contracts.Roles;
using MediatR;

namespace HIS.Security.Application.Roles.Queries;

public record GetRoleByIdQuery(Guid Id) : IRequest<RoleDto?>;