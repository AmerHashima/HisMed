using HIS.Identity.Contracts.SystemUsers;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Commands;

public record UpdateSystemUserCommand(UpdateSystemUserDto SystemUser) : IRequest<SystemUserDto>;