using HIS.Application.Common;
using HIS.Security.Contracts;

namespace HIS.Security.Application.AccessControl.Queries;

public sealed record GetUserPermissionsQuery(Guid UserId) : IQuery<UserPermissionsDto>;
