using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Models;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>For everyone with the secret link of a video interview.</summary>
[ApiController]
[Route("api/meetings")]
[AllowAnonymous]
public class MeetingsController : ControllerBase
{
    private readonly IMeetingService _meetingService;

    public MeetingsController(IMeetingService meetingService)
    {
        _meetingService = meetingService;
    }

    [HttpGet("{meetingCode}")]
    public async Task<ApiResponse> Get(string meetingCode, CancellationToken ct) =>
        ApiResponse.Ok(await _meetingService.GetAsync(meetingCode, ct));
}
