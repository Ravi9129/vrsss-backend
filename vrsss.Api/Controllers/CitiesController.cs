using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Middleware;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/cities")]
public class CitiesController(ICityService cities) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await cities.ListAsync(ct));

    [HttpPost]
    [RequireAccess(AdminPages.Lookups, AccessAction.Write)]
    public async Task<ApiResponse> Add(AddCityDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await cities.AddAsync(dto, ct));
}
