using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ApplicationNotes;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/applications/{jobApplicationId:int}/notes")]
public class ApplicationNotesController : ControllerBase
{
    private readonly IApplicationNoteService _applicationNoteService;

    public ApplicationNotesController(IApplicationNoteService applicationNoteService)
    {
        _applicationNoteService = applicationNoteService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<ApiResponse> List(int jobApplicationId, CancellationToken ct) =>
        ApiResponse.Ok(await _applicationNoteService.ListAsync(jobApplicationId, ct));

    [HttpPost]
    [RequireAccess(AdminPages.Candidates, AccessAction.Write)]
    public async Task<ApiResponse> Add(int jobApplicationId, AddApplicationNoteDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _applicationNoteService.AddAsync(jobApplicationId, dto, User.UserId(), ct));
}
