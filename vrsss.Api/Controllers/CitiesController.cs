using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Filters;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs.Cities;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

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
