using HIS.Identity.Contracts.Auth;
using MediatR;

namespace HIS.Identity.Application.Auth.Commands;

public class RefreshTokenCommand : IRequest<AuthResponseDto>
{
    public RefreshTokenDto RefreshTokenDto { get; set; } = null!;
}