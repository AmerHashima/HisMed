using HIS.Contracts.Querying;
using HIS.Security.Contracts.Roles;
using MediatR;

namespace HIS.Security.Application.Roles.Queries;

public record GetRoleDataQuery(QueryRequest QueryRequest) : IRequest<PagedResult<RoleDto>>;