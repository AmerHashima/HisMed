using HIS.Identity.Contracts.Auth;
using MediatR;

namespace HIS.Identity.Application.Auth.Commands;

public class RegisterCommand : IRequest<AuthResponseDto>
{
    public RegisterDto RegisterDto { get; set; } = null!;
}