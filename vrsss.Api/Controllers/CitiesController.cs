using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Cities;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/cities")]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cities;

    public CitiesController(ICityService cities)
    {
        _cities = cities;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _cities.ListAsync(ct));

    [HttpPost]
    [RequireAccess(AdminPages.Lookups, AccessAction.Write)]
    public async Task<ApiResponse> Add(AddCityDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _cities.AddAsync(dto, ct));
}
