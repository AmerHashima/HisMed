using HIS.Identity.Contracts.SystemUsers;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Commands;

public record CreateSystemUserCommand(CreateSystemUserDto SystemUser) : IRequest<SystemUserDto>;