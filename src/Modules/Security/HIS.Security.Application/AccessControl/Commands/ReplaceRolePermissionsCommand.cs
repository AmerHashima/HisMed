using HIS.Application.Common;
using HIS.Security.Contracts;

namespace HIS.Security.Application.AccessControl.Commands;

public sealed record ReplaceRolePermissionsCommand(Guid RoleId, ReplaceRolePermissionsRequest Request) : ICommand;
