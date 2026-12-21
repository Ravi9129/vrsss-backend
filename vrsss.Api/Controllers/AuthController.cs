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
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(ApiServiceExtensions.PublicPostLimit)]
    public async Task<ApiResponse> Login(LoginDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await auth.LoginAsync(dto, ct));
}
