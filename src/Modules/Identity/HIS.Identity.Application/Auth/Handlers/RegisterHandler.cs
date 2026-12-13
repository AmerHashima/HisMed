using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.Auth.Commands;
using HIS.Identity.Contracts.Auth;
using HIS.Identity.Contracts.SystemUsers;
using HIS.Identity.Domain;
using HIS.Security.Contracts;
using AutoMapper;
using MediatR;
using System.Security.Cryptography;

namespace HIS.Identity.Application.Auth.Handlers;

public class RegisterHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly ISystemUserRepository _userRepository;
    private readonly IRoleReferenceService _roles;
    private readonly IJwtService _jwtService;
    private readonly IMapper _mapper;

    public RegisterHandler(ISystemUserRepository userRepository, IRoleReferenceService roles, IJwtService jwtService, IMapper mapper)
    {
        _userRepository = userRepository;
        _roles = roles;
        _jwtService = jwtService;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var dto = request.RegisterDto;

        // Check if username is unique
        if (!await _userRepository.IsUsernameUniqueAsync(dto.Username, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Username '{dto.Username}' is already taken.");
        }

        // Check if email is unique (if provided)
        if (!string.IsNullOrEmpty(dto.Email))
        {
            if (!await _userRepository.IsEmailUniqueAsync(dto.Email, cancellationToken: cancellationToken))
            {
                throw new InvalidOperationException($"Email '{dto.Email}' is already in use.");
            }
        }

        // Check the role exists (RoleId is a required FK)
        if (dto.RoleId is not Guid roleId || !await _roles.ExistsAsync(roleId, cancellationToken))
        {
            throw new InvalidOperationException($"Role '{dto.RoleId}' was not found.");
        }

        // Hash password
        var (hashedPassword, salt) = HashPassword(dto.Password);

        // Create user
        var user = new SystemUser
        {
            Username = dto.Username,
            PasswordHash = hashedPassword,
            PasswordSalt = salt,
            Email = dto.Email,
            Mobile = dto.Mobile,
            FirstName = dto.FirstName,
            MiddleName = dto.MiddleName,
            LastName = dto.LastName,
            FullName = $"{dto.FirstName} {dto.MiddleName} {dto.LastName}".Trim().Replace("  ", " "),
         //   GenderLookupId = dto.GenderLookupId, // Fixed: Use GenderLookupId (Guid)
            BirthDate = dto.BirthDate,
          RoleId = dto.RoleId, // Fixed: Use RoleId (Guid)
            IsActive = true,
            TwoFactorEnabled = false,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, cancellationToken);

        // Reload with the role: the token and the response both carry its name.
        var createdUser = await _userRepository.GetByUsernameAsync(user.Username, cancellationToken) ?? user;

        // Generate tokens
        var token = _jwtService.GenerateToken(createdUser);
        var refreshToken = _jwtService.GenerateRefreshToken();

        var userDto = _mapper.Map<SystemUserDto>(createdUser);

        return new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            Expires = DateTime.UtcNow.AddMinutes(60),
            User = userDto
        };
    }

    private static (string hashedPassword, string salt) HashPassword(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        var saltBytes = new byte[32];
        rng.GetBytes(saltBytes);
        var salt = Convert.ToBase64String(saltBytes);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256);
        var hashedPassword = Convert.ToBase64String(pbkdf2.GetBytes(32));

        return (hashedPassword, salt);
    }
}