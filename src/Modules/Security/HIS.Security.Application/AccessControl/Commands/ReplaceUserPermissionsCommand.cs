using HIS.Application.Common;
using HIS.Security.Contracts;

namespace HIS.Security.Application.AccessControl.Commands;

public sealed record ReplaceUserPermissionsCommand(Guid UserId, ReplaceUserPermissionsRequest Request) : ICommand;
