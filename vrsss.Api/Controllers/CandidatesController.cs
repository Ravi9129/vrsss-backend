using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Candidates;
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
    private readonly ICandidateApplicationService _candidateApplicationService;

    public CandidatesController(
        ICandidateAccountService candidateAccountService,
        ICandidateApplicationService candidateApplicationService)
    {
        _candidateAccountService = candidateAccountService;
        _candidateApplicationService = candidateApplicationService;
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
        ApiResponse.Ok(await _candidateAccountService.GetCurrentAsync(CurrentCandidateId(), ct));

    [HttpGet("me/applications")]
    [Authorize(Policy = AuthPolicies.Candidate)]
    public async Task<ApiResponse> MyApplications(CancellationToken ct) =>
        ApiResponse.Ok(await _candidateApplicationService.ListMineAsync(CurrentCandidateId(), ct));

    private int CurrentCandidateId() =>
        User.CandidateId() ?? throw AppException.Unauthorized("Please sign in again.");
}
