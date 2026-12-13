using HIS.Identity.Contracts.SystemUsers;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Queries;

public record GetSystemUserListQuery(
    bool IncludeInactive = false,
    int? RoleId = null
) : IRequest<IEnumerable<SystemUserDto>>;