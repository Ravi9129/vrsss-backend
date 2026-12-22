using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Enums;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> ListPublic([FromQuery] PublicJobFilterDto filter, CancellationToken ct) =>
        ApiResponse.Ok(await _jobService.ListPublicAsync(filter, ct));

    [HttpGet("{jobId:int}")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetPublic(int jobId, CancellationToken ct) => ApiResponse.Ok(await _jobService.GetPublicAsync(jobId, ct));

    /// <summary>The filter values of the careers page.</summary>
    [HttpGet("filters")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetPublicOptions(CancellationToken ct) => ApiResponse.Ok(await _jobService.GetPublicOptionsAsync(ct));

    [HttpGet("team")]
    [RequireAccess(AdminPages.Jobs)]
    public async Task<ApiResponse> List([FromQuery] JobFilterDto filter, CancellationToken ct) =>
        ApiResponse.Ok(await _jobService.ListAsync(filter, ct));

    [HttpGet("team/{jobId:int}")]
    [RequireAccess(AdminPages.Jobs)]
    public async Task<ApiResponse> Get(int jobId, CancellationToken ct) => ApiResponse.Ok(await _jobService.GetAsync(jobId, ct));

    /// <summary>Titles for the dropdowns of the other pages.</summary>
    [HttpGet("options")]
    [RequireAccess(AdminPages.Any)]
    public async Task<ApiResponse> ListOptions(CancellationToken ct) => ApiResponse.Ok(await _jobService.ListOptionsAsync(ct));

    [HttpPost]
    [RequireAccess(AdminPages.Jobs, AccessAction.Write)]
    public async Task<ApiResponse> Create(SaveJobDto dto, CancellationToken ct)
    {
        await _jobService.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{jobId:int}")]
    [RequireAccess(AdminPages.Jobs, AccessAction.Write)]
    public async Task<ApiResponse> Update(int jobId, SaveJobDto dto, CancellationToken ct)
    {
        await _jobService.UpdateAsync(jobId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{jobId:int}/status")]
    [RequireAccess(AdminPages.Jobs, AccessAction.Write)]
    public async Task<ApiResponse> ChangeStatus(int jobId, ChangeJobStatusDto dto, CancellationToken ct)
    {
        await _jobService.ChangeStatusAsync(jobId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{jobId:int}")]
    [RequireAccess(AdminPages.Jobs, AccessAction.Delete)]
    public async Task<ApiResponse> Delete(int jobId, CancellationToken ct)
    {
        await _jobService.DeleteAsync(jobId, ct);
        return ApiResponse.Ok();
    }
}
