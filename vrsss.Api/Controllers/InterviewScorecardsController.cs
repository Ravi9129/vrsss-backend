using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/interviews/{interviewId:int}/scorecards")]
public class InterviewScorecardsController : ControllerBase
{
    private readonly IInterviewScorecardService _interviewScorecardService;

    public InterviewScorecardsController(IInterviewScorecardService interviewScorecardService)
    {
        _interviewScorecardService = interviewScorecardService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Interviews)]
    public async Task<ApiResponse> List(int interviewId, CancellationToken ct) =>
        ApiResponse.Ok(await _interviewScorecardService.ListAsync(interviewId, ct));

    /// <summary>The scorecard of the signed-in team member.</summary>
    [HttpPut("mine")]
    [RequireAccess(AdminPages.Interviews, AccessAction.Write)]
    public async Task<ApiResponse> Save(int interviewId, SaveInterviewScorecardDto dto, CancellationToken ct)
    {
        await _interviewScorecardService.SaveAsync(interviewId, dto, User.UserId(), ct);
        return ApiResponse.Ok();
    }
}
