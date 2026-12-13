using HIS.Contracts;
using HIS.Identity.Application.Auth.Commands;
using HIS.Identity.Contracts.Auth;
using HIS.Infrastructure.Common.Web;
using HIS.SharedKernel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIS.Identity.Infrastructure.Controllers;

/// <summary>Failures are turned into responses by the global exception middleware.</summary>
[Route("api/[controller]")]
public class AuthController(IMediator mediator) : BaseApiController
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
        [FromBody] LoginDto loginDto, CancellationToken cancellationToken) =>
        SuccessResponse(
            await mediator.Send(new LoginCommand { LoginDto = loginDto }, cancellationToken),
            LocalizedText.Pick("Login successful", "تم تسجيل الدخول"));

    /// <summary>Creates the first account of a new installation; refused once any user exists.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(
        [FromBody] RegisterDto registerDto, CancellationToken cancellationToken) =>
        SuccessResponse(
            await mediator.Send(new RegisterCommand { RegisterDto = registerDto }, cancellationToken),
            LocalizedText.Pick("Registration successful", "تم إنشاء الحساب"));

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RefreshToken(
        [FromBody] RefreshTokenDto refreshTokenDto, CancellationToken cancellationToken) =>
        SuccessResponse(await mediator.Send(new RefreshTokenCommand { RefreshTokenDto = refreshTokenDto }, cancellationToken));

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Logout(CancellationToken cancellationToken)
    {
        if (User.GetUserId() is { } userId && User.GetSessionId() is { } sessionId)
            await mediator.Send(new LogoutCommand(userId, sessionId), cancellationToken);
        return SuccessResponse(LocalizedText.Pick("Logout successful", "تم تسجيل الخروج"));
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> ChangePassword(
        [FromBody] ChangePasswordDto request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();
        await mediator.Send(new ChangePasswordCommand(userId, User.GetSessionId(), request), cancellationToken);
        return SuccessResponse(LocalizedText.Pick("Password changed", "تم تغيير كلمة المرور"));
    }
}
