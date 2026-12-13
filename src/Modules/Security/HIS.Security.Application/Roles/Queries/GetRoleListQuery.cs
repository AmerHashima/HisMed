using HIS.Security.Contracts.Roles;
using MediatR;

namespace HIS.Security.Application.Roles.Queries;

public record GetRoleListQuery() : IRequest<IEnumerable<RoleDto>>;