using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.Common.Validation;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Enums;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/interviews")]
public class InterviewsController : ControllerBase
{
    private readonly IInterviewService _interviewService;

    public InterviewsController(IInterviewService interviewService)
    {
        _interviewService = interviewService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Interviews)]
    public async Task<ApiResponse> List([FromQuery] InterviewFilterDto filter, CancellationToken ct) =>
        ApiResponse.Ok(await _interviewService.ListAsync(filter, ct));

    /// <summary>The numbers on the tabs.</summary>
    [HttpGet("counts")]
    [RequireAccess(AdminPages.Interviews)]
    public async Task<ApiResponse> Count(CancellationToken ct) => ApiResponse.Ok(await _interviewService.CountAsync(ct));

    [HttpGet("calendar")]
    [RequireAccess(AdminPages.Interviews)]
    public async Task<ApiResponse> ListCalendar([UsualDate] DateOnly from, [UsualDate] DateOnly to, CancellationToken ct) =>
        ApiResponse.Ok(await _interviewService.ListCalendarAsync(from, to, ct));

    [HttpGet("{interviewId:int}/attendance")]
    [RequireAccess(AdminPages.Interviews)]
    public async Task<ApiResponse> ListAttendance(int interviewId, CancellationToken ct) =>
        ApiResponse.Ok(await _interviewService.ListAttendanceAsync(interviewId, ct));

    [HttpPost]
    [RequireAccess(AdminPages.Interviews, AccessAction.Write)]
    public async Task<ApiResponse> Create(SaveInterviewDto dto, CancellationToken ct)
    {
        await _interviewService.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{interviewId:int}")]
    [RequireAccess(AdminPages.Interviews, AccessAction.Write)]
    public async Task<ApiResponse> Update(int interviewId, SaveInterviewDto dto, CancellationToken ct)
    {
        await _interviewService.UpdateAsync(interviewId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{interviewId:int}")]
    [RequireAccess(AdminPages.Interviews, AccessAction.Delete)]
    public async Task<ApiResponse> Delete(int interviewId, CancellationToken ct)
    {
        await _interviewService.DeleteAsync(interviewId, ct);
        return ApiResponse.Ok();
    }
}
