using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/enquiries")]
public class ContactEnquiriesController : ControllerBase
{
    private readonly IContactEnquiryService _contactEnquiryService;

    public ContactEnquiriesController(IContactEnquiryService contactEnquiryService)
    {
        _contactEnquiryService = contactEnquiryService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Enquiries)]
    public async Task<ApiResponse> List([FromQuery] ContactEnquiryFilterDto filter, CancellationToken ct) =>
        ApiResponse.Ok(await _contactEnquiryService.ListAsync(filter, ct));

    [HttpPut("{contactEnquiryId:int}")]
    [RequireAccess(AdminPages.Enquiries, AccessAction.Write)]
    public async Task<ApiResponse> FollowUp(int contactEnquiryId, FollowUpContactEnquiryDto dto, CancellationToken ct)
    {
        await _contactEnquiryService.FollowUpAsync(contactEnquiryId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitExtensions.PublicPostLimit)]
    [IgnoreBots]
    public async Task<ApiResponse> Submit(SubmitContactEnquiryDto dto, CancellationToken ct)
    {
        await _contactEnquiryService.SubmitAsync(dto, ct);
        return ApiResponse.Ok();
    }
}
