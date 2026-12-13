using HIS.Identity.Contracts.SystemUsers;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Queries;

public record GetSystemUserByIdQuery(Guid Id) : IRequest<SystemUserDto?>;