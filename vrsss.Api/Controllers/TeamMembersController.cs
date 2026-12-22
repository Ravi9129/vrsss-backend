using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>Names of the team for dropdowns. The accounts themselves are in UsersController.</summary>
[ApiController]
[Route("api/team-members")]
public class TeamMembersController : ControllerBase
{
    private readonly IRecruiterService _recruiterService;

    public TeamMembersController(IRecruiterService recruiterService)
    {
        _recruiterService = recruiterService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Any)]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _recruiterService.ListAsync(ct));
}
