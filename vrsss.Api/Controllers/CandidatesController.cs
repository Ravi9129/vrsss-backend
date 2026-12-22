using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Auth;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>Job seekers' accounts on the website. Applying works without one.</summary>
[ApiController]
[Route("api/candidates")]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateAccountService _candidateAccountService;

    public CandidatesController(ICandidateAccountService candidateAccountService)
    {
        _candidateAccountService = candidateAccountService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitExtensions.PublicPostLimit)]
    [IgnoreBots]
    public async Task<ApiResponse> Register(RegisterCandidateDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _candidateAccountService.RegisterAsync(dto, ct));

    [HttpGet("me")]
    [Authorize(Policy = AuthPolicies.Candidate)]
    public async Task<ApiResponse> Me(CancellationToken ct) =>
        ApiResponse.Ok(await _candidateAccountService.GetCurrentAsync(User.RequireCandidateId(), ct));

    [HttpPut("me")]
    [Authorize(Policy = AuthPolicies.Candidate)]
    public async Task<ApiResponse> UpdateMe(UpdateCandidateDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _candidateAccountService.UpdateAsync(User.RequireCandidateId(), dto, ct));

    [HttpPost("me/change-password")]
    [Authorize(Policy = AuthPolicies.Candidate)]
    [EnableRateLimiting(RateLimitExtensions.PublicPostLimit)]
    public async Task<ApiResponse> ChangePassword(ChangePasswordDto dto, CancellationToken ct)
    {
        await _candidateAccountService.ChangePasswordAsync(User.RequireCandidateId(), dto, ct);
        return ApiResponse.Ok();
    }
}
