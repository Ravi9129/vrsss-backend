using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.JobMasters;
using vrsss.Api.Enums;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/job-masters")]
public class JobMastersController : ControllerBase
{
    private readonly IJobMasterService _jobMasterService;

    public JobMastersController(IJobMasterService jobMasterService)
    {
        _jobMasterService = jobMasterService;
    }

    /// <summary>For every signed-in user, because the job form needs the values too.</summary>
    [HttpGet]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _jobMasterService.ListAsync(ct));

    /// <summary>For visitors of the website: the application and contact forms.</summary>
    [HttpGet("public")]
    [AllowAnonymous]
    public async Task<ApiResponse> ListPublic(CancellationToken ct) =>
        ApiResponse.Ok(await _jobMasterService.ListPublicAsync(ct));

    [HttpPost]
    [RequireAccess(AdminPages.Lookups, AccessAction.Write)]
    public async Task<ApiResponse> Add(AddJobMasterDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _jobMasterService.AddAsync(dto, ct));

    [HttpPut("{jobMasterId:int}")]
    [RequireAccess(AdminPages.Lookups, AccessAction.Write)]
    public async Task<ApiResponse> Rename(int jobMasterId, RenameJobMasterDto dto, CancellationToken ct)
    {
        await _jobMasterService.RenameAsync(jobMasterId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{jobMasterId:int}")]
    [RequireAccess(AdminPages.Lookups, AccessAction.Delete)]
    public async Task<ApiResponse> Delete(int jobMasterId, CancellationToken ct)
    {
        await _jobMasterService.DeleteAsync(jobMasterId, ct);
        return ApiResponse.Ok();
    }
}
