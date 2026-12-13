using MediatR;

namespace HIS.Identity.Application.Auth.Commands;

public class LogoutCommand : IRequest<bool>
{
    public string Token { get; set; } = string.Empty;
}