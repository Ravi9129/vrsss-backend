using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Middleware;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController(IJobService jobs) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await jobs.ListAsync(ct));

    [HttpPost]
    [RequireAccess(AdminPages.Jobs, AccessAction.Write)]
    public async Task<ApiResponse> Create(SaveJobDto dto, CancellationToken ct)
    {
        await jobs.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{id:int}")]
    [RequireAccess(AdminPages.Jobs, AccessAction.Write)]
    public async Task<ApiResponse> Update(int id, SaveJobDto dto, CancellationToken ct)
    {
        await jobs.UpdateAsync(id, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{id:int}")]
    [RequireAccess(AdminPages.Jobs, AccessAction.Delete)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await jobs.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}
