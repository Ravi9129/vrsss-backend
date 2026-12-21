using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Extensions;
using vrsss.Api.Middleware;
using vrsss.Api.Models;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationsController(IApplicationService applications) : ControllerBase
{
    /// <summary>The resume plus room for the text fields.</summary>
    private const int MaxRequestBytes = SubmitApplicationDto.MaxResumeBytes + 1024 * 1024;

    [HttpGet]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await applications.ListAsync(ct));

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(ApiServiceExtensions.PublicPostLimit)]
    [RequestSizeLimit(MaxRequestBytes)]
    public async Task<ApiResponse> Submit([FromForm] ApplicationForm form, CancellationToken ct)
    {
        await using var resume = form.Resume.OpenReadStream();
        await applications.SubmitAsync(form.ToDto(resume), ct);
        return ApiResponse.Ok();
    }
}
