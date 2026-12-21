using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Models;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>Client statuses, pipeline stages and interview statuses for the admin dropdowns. Needs a sign-in.</summary>
[ApiController]
[Route("api/workflow-options")]
public class WorkflowOptionsController : ControllerBase
{
    private readonly IWorkflowOptionService _workflowOptionService;

    public WorkflowOptionsController(IWorkflowOptionService workflowOptionService)
    {
        _workflowOptionService = workflowOptionService;
    }

    [HttpGet]
    public ApiResponse Get() => ApiResponse.Ok(_workflowOptionService.Get());
}
