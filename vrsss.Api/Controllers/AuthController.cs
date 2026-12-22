using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Auth;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting(RateLimitExtensions.PublicPostLimit)]
public class AuthController : ControllerBase
{
    private readonly ISignInService _signInService;
    private readonly IAccountService _accountService;
    private readonly IUserSessionService _userSessionService;
    private readonly IPasswordResetService _passwordResetService;

    public AuthController(
        ISignInService signInService,
        IAccountService accountService,
        IUserSessionService userSessionService,
        IPasswordResetService passwordResetService)
    {
        _signInService = signInService;
        _accountService = accountService;
        _userSessionService = userSessionService;
        _passwordResetService = passwordResetService;
    }

    /// <summary>The one sign-in page of the website: team members and candidates alike.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ApiResponse> Login(LoginDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _signInService.SignInAsync(dto, ct));

    /// <summary>Always answers the same, so nobody can find out which emails have an account.</summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<ApiResponse> ForgotPassword(ForgotPasswordDto dto, CancellationToken ct)
    {
        await _passwordResetService.RequestAsync(dto, ct);
        return ApiResponse.Ok();
    }

    /// <summary>With the token of the email.</summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ApiResponse> ResetPassword(ResetPasswordDto dto, CancellationToken ct)
    {
        await _passwordResetService.ResetAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ApiResponse> Refresh(RefreshTokenDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _userSessionService.RefreshAsync(dto.RefreshToken, ct));

    /// <summary>Anonymous, so signing out also works after the short token has run out.</summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<ApiResponse> Logout(RefreshTokenDto dto, CancellationToken ct)
    {
        await _userSessionService.EndAsync(dto.RefreshToken, ct);
        return ApiResponse.Ok();
    }

    /// <summary>The website asks this on every admin page, so it always shows the current access.</summary>
    [HttpGet("me")]
    [DisableRateLimiting]
    public async Task<ApiResponse> Me(CancellationToken ct) =>
        ApiResponse.Ok(await _accountService.GetCurrentAsync(User.UserId(), User.SessionId(), ct));

    [HttpPost("change-password")]
    public async Task<ApiResponse> ChangePassword(ChangePasswordDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _accountService.ChangePasswordAsync(User.UserId(), User.SessionId(), dto, ct));
}
