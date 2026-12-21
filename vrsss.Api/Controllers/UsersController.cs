using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Users;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>Team members of the admin panel. Admins only.</summary>
[ApiController]
[Route("api/users")]
[RequireAccess]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _userService.ListAsync(ct));

    [HttpPost]
    public async Task<ApiResponse> Create(SaveUserDto dto, CancellationToken ct)
    {
        await _userService.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{userId:int}")]
    public async Task<ApiResponse> Update(int userId, SaveUserDto dto, CancellationToken ct)
    {
        await _userService.UpdateAsync(userId, dto, User.UserId(), ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{userId:int}")]
    public async Task<ApiResponse> Delete(int userId, CancellationToken ct)
    {
        await _userService.DeleteAsync(userId, User.UserId(), ct);
        return ApiResponse.Ok();
    }
}
