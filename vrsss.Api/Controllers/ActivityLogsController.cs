using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ActivityLogs;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>Who changed what. Admins only, and nobody can change or delete an entry.</summary>
[ApiController]
[Route("api/activity-logs")]
[RequireAccess]
public class ActivityLogsController : ControllerBase
{
    private readonly IActivityLogService _activityLogService;

    public ActivityLogsController(IActivityLogService activityLogService)
    {
        _activityLogService = activityLogService;
    }

    [HttpGet]
    public async Task<ApiResponse> List([FromQuery] ActivityLogFilterDto filter, CancellationToken ct) =>
        ApiResponse.Ok(await _activityLogService.ListAsync(filter, ct));
}
