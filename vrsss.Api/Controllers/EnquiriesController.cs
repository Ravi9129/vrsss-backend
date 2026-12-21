using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Extensions;
using vrsss.Api.Middleware;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/enquiries")]
public class EnquiriesController(IEnquiryService enquiries) : ControllerBase
{
    [HttpGet]
    [RequireAccess(AdminPages.Enquiries)]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await enquiries.ListAsync(ct));

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(ApiServiceExtensions.PublicPostLimit)]
    public async Task<ApiResponse> Submit(SubmitEnquiryDto dto, CancellationToken ct)
    {
        await enquiries.SubmitAsync(dto, ct);
        return ApiResponse.Ok();
    }
}
