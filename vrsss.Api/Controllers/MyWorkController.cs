using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/my-work")]
public class MyWorkController : ControllerBase
{
    private readonly IMyWorkService _myWorkService;

    public MyWorkController(IMyWorkService myWorkService)
    {
        _myWorkService = myWorkService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Any)]
    public async Task<ApiResponse> Get(CancellationToken ct) => ApiResponse.Ok(await _myWorkService.GetAsync(User.UserId(), ct));
}
