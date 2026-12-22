using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/applications")]
public class JobApplicationsController : ControllerBase
{
    /// <summary>The resume plus room for the text fields.</summary>
    private const int MaxRequestBytes = Resume.MaxBytes + 1024 * 1024;

    private readonly IJobApplicationService _jobApplicationService;
    private readonly IApplicationSubmissionService _applicationSubmissionService;

    public JobApplicationsController(
        IJobApplicationService jobApplicationService, IApplicationSubmissionService applicationSubmissionService)
    {
        _jobApplicationService = jobApplicationService;
        _applicationSubmissionService = applicationSubmissionService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<ApiResponse> List([FromQuery] JobApplicationFilterDto filter, CancellationToken ct) =>
        ApiResponse.Ok(await _jobApplicationService.ListAsync(filter, ct));

    [HttpGet("pipeline")]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<ApiResponse> ListPipeline(int? jobId, CancellationToken ct) =>
        ApiResponse.Ok(await _jobApplicationService.ListPipelineAsync(jobId, ct));

    [HttpGet("{jobApplicationId:int}/history")]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<ApiResponse> ListHistory(int jobApplicationId, CancellationToken ct) =>
        ApiResponse.Ok(await _jobApplicationService.ListHistoryAsync(jobApplicationId, ct));

    [HttpGet("{jobApplicationId:int}/resume")]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<FileContentResult> DownloadResume(int jobApplicationId, CancellationToken ct)
    {
        var file = await _jobApplicationService.GetResumeAsync(jobApplicationId, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpPut("{jobApplicationId:int}/status")]
    [RequireAccess(AdminPages.Candidates, AccessAction.Write)]
    public async Task<ApiResponse> ChangeStatus(int jobApplicationId, ChangeApplicationStatusDto dto, CancellationToken ct)
    {
        await _jobApplicationService.ChangeStatusAsync(jobApplicationId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{jobApplicationId:int}/recruiter")]
    [RequireAccess(AdminPages.Candidates, AccessAction.Write)]
    public async Task<ApiResponse> AssignRecruiter(int jobApplicationId, AssignRecruiterDto dto, CancellationToken ct)
    {
        await _jobApplicationService.AssignRecruiterAsync(jobApplicationId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitExtensions.PublicPostLimit)]
    [RequestSizeLimit(MaxRequestBytes)]
    [IgnoreBots]
    public async Task<ApiResponse> Submit([FromForm] SubmitJobApplicationDto dto, CancellationToken ct)
    {
        // A signed-in candidate's application is linked to their account; anyone else applies without one.
        await _applicationSubmissionService.SubmitAsync(dto, User.CandidateId(), ct);
        return ApiResponse.Ok();
    }
}
