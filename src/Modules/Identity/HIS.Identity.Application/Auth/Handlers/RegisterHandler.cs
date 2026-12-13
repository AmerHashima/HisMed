using HIS.Application.Common.Exceptions;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.Auth.Commands;
using HIS.Identity.Contracts.Auth;
using HIS.Identity.Domain;
using HIS.Security.Contracts;
using MediatR;

namespace HIS.Identity.Application.Auth.Handlers;

/// <summary>
/// Creates the first account of a new installation. Anyone can call it, so it closes as soon as one user exists;
/// later accounts are created by an administrator.
/// </summary>
public sealed class RegisterHandler(ISystemUserRepository users, IRoleReferenceService roles, ISessionService sessions)
    : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await users.AnyAsync(cancellationToken))
            throw new ForbiddenException(IdentityMessages.RegistrationClosed);

        var dto = request.RegisterDto;
        if (dto.RoleId is not { } roleId || !await roles.ExistsAsync(roleId, cancellationToken))
            throw new InvalidOperationException(IdentityMessages.RoleNotFound);

        var user = new SystemUser
        {
            Username = dto.Username,
            Email = dto.Email,
            Mobile = dto.Mobile,
            FirstName = dto.FirstName,
            MiddleName = dto.MiddleName,
            LastName = dto.LastName,
            FullName = dto.FullName,
            BirthDate = dto.BirthDate,
            RoleId = roleId
        };
        user.SetPassword(dto.Password);
        await users.AddAsync(user, cancellationToken);

        return await sessions.OpenAsync(user, cancellationToken);
    }
}
