using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Cities;
using vrsss.Api.Enums;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/cities")]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cityService;

    public CitiesController(ICityService cityService)
    {
        _cityService = cityService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _cityService.ListAsync(ct));

    [HttpPost]
    [RequireAccess(AdminPages.Lookups, AccessAction.Write)]
    public async Task<ApiResponse> Add(SaveCityDto dto, CancellationToken ct) =>
        ApiResponse.Ok(await _cityService.AddAsync(dto, ct));

    [HttpPut("{cityId:int}")]
    [RequireAccess(AdminPages.Lookups, AccessAction.Write)]
    public async Task<ApiResponse> Rename(int cityId, SaveCityDto dto, CancellationToken ct)
    {
        await _cityService.RenameAsync(cityId, dto, ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{cityId:int}")]
    [RequireAccess(AdminPages.Lookups, AccessAction.Delete)]
    public async Task<ApiResponse> Delete(int cityId, CancellationToken ct)
    {
        await _cityService.DeleteAsync(cityId, ct);
        return ApiResponse.Ok();
    }
}
