using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>Jobs that the signed-in candidate marked for later.</summary>
[ApiController]
[Route("api/candidates/me/saved-jobs")]
[Authorize(Policy = AuthPolicies.Candidate)]
[RequireCandidate]
public class SavedJobsController : ControllerBase
{
    private readonly ISavedJobService _savedJobService;

    public SavedJobsController(ISavedJobService savedJobService)
    {
        _savedJobService = savedJobService;
    }

    [HttpGet]
    public async Task<ApiResponse> List(CancellationToken ct) =>
        ApiResponse.Ok(await _savedJobService.ListAsync(User.RequireCandidateId(), ct));

    [HttpPut("{jobId:int}")]
    public async Task<ApiResponse> Save(int jobId, CancellationToken ct)
    {
        await _savedJobService.SaveAsync(User.RequireCandidateId(), jobId, ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{jobId:int}")]
    public async Task<ApiResponse> Remove(int jobId, CancellationToken ct)
    {
        await _savedJobService.RemoveAsync(User.RequireCandidateId(), jobId, ct);
        return ApiResponse.Ok();
    }
}
