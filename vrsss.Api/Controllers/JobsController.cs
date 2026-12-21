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
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _jobService.ListAsync(ct));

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

    [HttpDelete("{jobId:int}")]
    [RequireAccess(AdminPages.Jobs, AccessAction.Delete)]
    public async Task<ApiResponse> Delete(int jobId, CancellationToken ct)
    {
        await _jobService.DeleteAsync(jobId, ct);
        return ApiResponse.Ok();
    }
}
