using AutoMapper;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.SystemUsers.Commands;
using HIS.Identity.Contracts.SystemUsers;
using HIS.Identity.Domain;
using HIS.Security.Contracts;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Handlers;

public sealed class CreateSystemUserHandler(
    ISystemUserRepository users,
    IRoleReferenceService roles,
    IUserAccountGuard guard,
    IMapper mapper) : IRequestHandler<CreateSystemUserCommand, SystemUserDto>
{
    public async Task<SystemUserDto> Handle(CreateSystemUserCommand request, CancellationToken cancellationToken)
    {
        var dto = request.SystemUser;
        if (!await users.IsUsernameUniqueAsync(dto.Username, cancellationToken: cancellationToken))
            throw new InvalidOperationException(IdentityMessages.UsernameTaken);
        if (!string.IsNullOrEmpty(dto.Email) && !await users.IsEmailUniqueAsync(dto.Email, cancellationToken: cancellationToken))
            throw new InvalidOperationException(IdentityMessages.EmailTaken);
        if (!await roles.ExistsAsync(dto.RoleId, cancellationToken))
            throw new InvalidOperationException(IdentityMessages.RoleNotFound);
        await guard.EnsureCanManageRoleAsync(dto.RoleId, cancellationToken);

        var user = mapper.Map<SystemUser>(dto);
        user.SetPassword(dto.Password);
        user.FullName = $"{user.FirstName} {user.MiddleName} {user.LastName}".Trim().Replace("  ", " ");

        return mapper.Map<SystemUserDto>(await users.AddAsync(user, cancellationToken));
    }
}
