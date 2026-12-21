using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Extensions;
using vrsss.Api.Filters;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs.Users;
using vrsss.Application.Interfaces.Services;

namespace vrsss.Api.Controllers;

/// <summary>Team members of the admin panel. Admins only.</summary>
[ApiController]
[Route("api/users")]
[RequireAccess]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await _users.ListAsync(ct));

    [HttpPost]
    public async Task<ApiResponse> Create(SaveUserDto dto, CancellationToken ct)
    {
        await _users.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse> Update(int id, SaveUserDto dto, CancellationToken ct)
    {
        await _users.UpdateAsync(id, dto, User.Id(), ct);
        return ApiResponse.Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await _users.DeleteAsync(id, User.Id(), ct);
        return ApiResponse.Ok();
    }
}
