using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Extensions;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting(ApiServiceExtensions.PublicPostLimit)]
public class AuthController(IAuthService auth, IAccountService accounts, ISessionService sessions) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ApiResponse> Login(LoginDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await auth.LoginAsync(dto, ct));

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ApiResponse> Register(RegisterDto dto, CancellationToken ct)
    {
        await accounts.RegisterAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ApiResponse> Refresh(RefreshTokenDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await sessions.RefreshAsync(dto.RefreshToken, ct));

    /// <summary>Anonymous, so signing out also works after the short token has run out.</summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<ApiResponse> Logout(RefreshTokenDto dto, CancellationToken ct)
    {
        await sessions.EndAsync(dto.RefreshToken, ct);
        return ApiResponse.Ok();
    }

    [HttpPost("change-password")]
    public async Task<ApiResponse> ChangePassword(ChangePasswordDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await accounts.ChangePasswordAsync(User.Id(), User.SessionId(), dto, ct));
}
