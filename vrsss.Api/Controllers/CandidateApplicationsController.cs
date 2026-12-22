using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>What a signed-in candidate does with their own applications, interviews and offers.</summary>
[ApiController]
[Route("api/candidates/me")]
[Authorize(Policy = AuthPolicies.Candidate)]
[RequireCandidate]
public class CandidateApplicationsController : ControllerBase
{
    private readonly ICandidateApplicationService _candidateApplicationService;
    private readonly IApplicationSubmissionService _applicationSubmissionService;
    private readonly ICandidateInterviewService _candidateInterviewService;
    private readonly IOfferService _offerService;

    public CandidateApplicationsController(
        ICandidateApplicationService candidateApplicationService,
        IApplicationSubmissionService applicationSubmissionService,
        ICandidateInterviewService candidateInterviewService,
        IOfferService offerService)
    {
        _candidateApplicationService = candidateApplicationService;
        _applicationSubmissionService = applicationSubmissionService;
        _candidateInterviewService = candidateInterviewService;
        _offerService = offerService;
    }

    [HttpGet("applications")]
    public async Task<ApiResponse> List(CancellationToken ct) =>
        ApiResponse.Ok(await _candidateApplicationService.ListMineAsync(User.RequireCandidateId(), ct));

    /// <summary>One-click application with the saved profile and resume.</summary>
    [HttpPost("applications")]
    [EnableRateLimiting(RateLimitExtensions.PublicPostLimit)]
    public async Task<ApiResponse> Apply(QuickApplyDto dto, CancellationToken ct)
    {
        await _applicationSubmissionService.SubmitFromProfileAsync(User.RequireCandidateId(), dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPost("applications/{jobApplicationId:int}/withdraw")]
    public async Task<ApiResponse> Withdraw(int jobApplicationId, CancellationToken ct)
    {
        await _candidateApplicationService.WithdrawAsync(User.RequireCandidateId(), jobApplicationId, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("interviews/{interviewId:int}/response")]
    public async Task<ApiResponse> RespondToInterview(int interviewId, RespondToInterviewDto dto, CancellationToken ct)
    {
        await _candidateInterviewService.RespondAsync(User.RequireCandidateId(), interviewId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("offers/{offerId:int}/response")]
    public async Task<ApiResponse> RespondToOffer(int offerId, RespondToOfferDto dto, CancellationToken ct)
    {
        await _offerService.RespondAsync(User.RequireCandidateId(), offerId, dto, ct);
        return ApiResponse.Ok();
    }
}
