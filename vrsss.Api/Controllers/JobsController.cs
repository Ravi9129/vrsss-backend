using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Filters;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs.Jobs;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobs;

    public JobsController(IJobService jobs)
    {
        _jobs = jobs;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _jobs.ListAsync(ct));

    [HttpPost]
    [RequireAccess(AdminPages.Jobs, AccessAction.Write)]
    public async Task<ApiResponse> Create(SaveJobDto dto, CancellationToken ct)
    {
        await _jobs.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{id:int}")]
    [RequireAccess(AdminPages.Jobs, AccessAction.Write)]
    public async Task<ApiResponse> Update(int id, SaveJobDto dto, CancellationToken ct)
    {
        await _jobs.UpdateAsync(id, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{id:int}")]
    [RequireAccess(AdminPages.Jobs, AccessAction.Delete)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await _jobs.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}
