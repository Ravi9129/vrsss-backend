using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>The resume on the profile of the signed-in candidate.</summary>
[ApiController]
[Route("api/candidates/me/resume")]
[Authorize(Policy = AuthPolicies.Candidate)]
[RequireCandidate]
public class CandidateResumesController : ControllerBase
{
    private const int MaxRequestBytes = Resume.MaxBytes + 1024 * 1024;

    private readonly ICandidateResumeService _candidateResumeService;

    public CandidateResumesController(ICandidateResumeService candidateResumeService)
    {
        _candidateResumeService = candidateResumeService;
    }

    [HttpGet]
    public async Task<ApiResponse> GetDetails(CancellationToken ct) =>
        ApiResponse.Ok(await _candidateResumeService.GetDetailsAsync(User.RequireCandidateId(), ct));

    [HttpGet("file")]
    public async Task<FileContentResult> Download(CancellationToken ct)
    {
        var file = await _candidateResumeService.DownloadAsync(User.RequireCandidateId(), ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpPut]
    [RequestSizeLimit(MaxRequestBytes)]
    public async Task<ApiResponse> Save(IFormFile resume, CancellationToken ct) =>
        ApiResponse.Ok(await _candidateResumeService.SaveAsync(User.RequireCandidateId(), resume, ct));

    [HttpDelete]
    public async Task<ApiResponse> Delete(CancellationToken ct)
    {
        await _candidateResumeService.DeleteAsync(User.RequireCandidateId(), ct);
        return ApiResponse.Ok();
    }
}
