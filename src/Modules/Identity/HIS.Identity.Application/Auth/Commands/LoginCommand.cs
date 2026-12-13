using HIS.Identity.Contracts.Auth;
using MediatR;

namespace HIS.Identity.Application.Auth.Commands;

public class LoginCommand : IRequest<AuthResponseDto>
{
    public LoginDto LoginDto { get; set; } = null!;
}