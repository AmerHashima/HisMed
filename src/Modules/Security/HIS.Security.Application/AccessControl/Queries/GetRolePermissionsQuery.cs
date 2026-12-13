using HIS.Application.Common;
using HIS.Security.Contracts;

namespace HIS.Security.Application.AccessControl.Queries;

public sealed record GetRolePermissionsQuery(Guid RoleId) : IQuery<RolePermissionsDto>;
