using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Reports;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Reports)]
    public async Task<ApiResponse> Get([FromQuery] ReportFilterDto filter, CancellationToken ct) =>
        ApiResponse.Ok(await _reportService.GetAsync(filter, ct));
}
