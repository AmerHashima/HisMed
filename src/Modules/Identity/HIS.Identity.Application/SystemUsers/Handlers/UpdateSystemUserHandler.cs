using AutoMapper;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.SystemUsers.Commands;
using HIS.Identity.Contracts.SystemUsers;
using HIS.Security.Contracts;
using MediatR;

namespace HIS.Identity.Application.SystemUsers.Handlers;

public sealed class UpdateSystemUserHandler(
    ISystemUserRepository users,
    IRoleReferenceService roles,
    ISessionService sessions,
    IUserAccountGuard guard,
    IMapper mapper) : IRequestHandler<UpdateSystemUserCommand, SystemUserDto>
{
    public async Task<SystemUserDto> Handle(UpdateSystemUserCommand request, CancellationToken cancellationToken)
    {
        var dto = request.SystemUser;
        var user = await users.GetByIdAsync(dto.Oid, cancellationToken)
            ?? throw new KeyNotFoundException(IdentityMessages.UserNotFound);

        if (!await users.IsUsernameUniqueAsync(dto.Username, dto.Oid, cancellationToken))
            throw new InvalidOperationException(IdentityMessages.UsernameTaken);
        if (!string.IsNullOrEmpty(dto.Email) && !await users.IsEmailUniqueAsync(dto.Email, dto.Oid, cancellationToken))
            throw new InvalidOperationException(IdentityMessages.EmailTaken);

        var roleChanged = user.RoleId != dto.RoleId;
        if (guard.IsCurrentUser(user.Oid) && (roleChanged || !dto.IsActive))
            throw new InvalidOperationException(IdentityMessages.CannotDisableOwnAccount);
        await guard.EnsureCanManageRoleAsync(user.RoleId, cancellationToken);
        if (roleChanged)
        {
            if (!await roles.ExistsAsync(dto.RoleId, cancellationToken))
                throw new InvalidOperationException(IdentityMessages.RoleNotFound);
            await guard.EnsureCanManageRoleAsync(dto.RoleId, cancellationToken);
        }

        var deactivated = user.IsActive && !dto.IsActive;
        user.Username = dto.Username;
        user.Email = dto.Email;
        user.Mobile = dto.Mobile;
        user.FirstName = dto.FirstName;
        user.MiddleName = dto.MiddleName;
        user.LastName = dto.LastName;
        user.FullName = $"{dto.FirstName} {dto.MiddleName} {dto.LastName}".Trim().Replace("  ", " ");
        user.GenderLookupId = dto.GenderLookupId;
        user.BirthDate = dto.BirthDate;
        user.RoleId = dto.RoleId;
        user.IsActive = dto.IsActive;
        user.TwoFactorEnabled = dto.TwoFactorEnabled;
        await users.UpdateAsync(user, cancellationToken);

        if (deactivated)
            await sessions.RevokeAllAsync(user.Oid, "Account deactivated", cancellationToken: cancellationToken);

        return mapper.Map<SystemUserDto>(user);
    }
}
