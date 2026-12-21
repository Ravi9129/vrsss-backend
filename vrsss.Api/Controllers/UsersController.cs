using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Extensions;
using vrsss.Api.Middleware;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>Team members of the admin panel. Admins only.</summary>
[ApiController]
[Route("api/users")]
[RequireAccess]
public class UsersController(IUserService users) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await users.ListAsync(ct));

    [HttpPost]
    public async Task<ApiResponse> Create(SaveUserDto dto, CancellationToken ct)
    {
        await users.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse> Update(int id, SaveUserDto dto, CancellationToken ct)
    {
        await users.UpdateAsync(id, dto, User.Id(), ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await users.DeleteAsync(id, User.Id(), ct);
        return ApiResponse.Ok();
    }
}
