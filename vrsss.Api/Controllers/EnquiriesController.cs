using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs.Enquiries;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/enquiries")]
public class EnquiriesController : ControllerBase
{
    private readonly IEnquiryService _enquiries;

    public EnquiriesController(IEnquiryService enquiries)
    {
        _enquiries = enquiries;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Enquiries)]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _enquiries.ListAsync(ct));

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitExtensions.PublicPostLimit)]
    public async Task<ApiResponse> Submit(SubmitEnquiryDto dto, CancellationToken ct)
    {
        await _enquiries.SubmitAsync(dto, ct);
        return ApiResponse.Ok();
    }
}
