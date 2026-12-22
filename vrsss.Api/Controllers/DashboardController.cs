using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Any)]
    public async Task<ApiResponse> Get(CancellationToken ct) => ApiResponse.Ok(await _dashboardService.GetAsync(User.UserId(), ct));
}
