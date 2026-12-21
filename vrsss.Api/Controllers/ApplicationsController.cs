using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Applications;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    /// <summary>The resume plus room for the text fields.</summary>
    private const int MaxRequestBytes = Resume.MaxBytes + 1024 * 1024;

    private readonly IApplicationService _applications;

    public ApplicationsController(IApplicationService applications)
    {
        _applications = applications;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _applications.ListAsync(ct));

    [HttpGet("{id:int}/resume")]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<FileContentResult> DownloadResume(int id, CancellationToken ct)
    {
        var file = await _applications.GetResumeAsync(id, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitExtensions.PublicPostLimit)]
    [RequestSizeLimit(MaxRequestBytes)]
    public async Task<ApiResponse> Submit([FromForm] SubmitApplicationDto dto, CancellationToken ct)
    {
        await _applications.SubmitAsync(dto, ct);
        return ApiResponse.Ok();
    }
}
