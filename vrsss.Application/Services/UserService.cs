using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs.Users;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Application.Mappings;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly ISessionService _sessions;
    private readonly IUserFactory _factory;

    public UserService(IUserRepository users, ISessionService sessions, IUserFactory factory)
    {
        _users = users;
        _sessions = sessions;
        _factory = factory;
    }

    public async Task<List<UserDto>> ListAsync(CancellationToken ct) =>
        (await _users.ListAsync(ct)).ConvertAll(user => user.ToDto());

    public async Task CreateAsync(SaveUserDto dto, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(dto.Password))
        {
            throw AppException.BadRequest("Enter a password for the new user.");
        }

        await EnsureEmailIsFreeAsync(dto.Email, 0, ct);
        await _users.AddAsync(_factory.Create(dto), ct);
    }

    public async Task UpdateAsync(int id, SaveUserDto dto, int currentUserId, CancellationToken ct)
    {
        // An admin who locks themselves out could leave nobody able to manage users.
        if (id == currentUserId && (dto.Role != UserRole.Admin || !dto.IsActive))
        {
            throw AppException.BadRequest("You cannot remove your own admin access.");
        }

        var user = await GetAsync(id, ct);
        await EnsureEmailIsFreeAsync(dto.Email, id, ct);
        _factory.Apply(user, dto);
        await _users.UpdateAsync(user, ct);

        // Access is checked on every request, so only these two need a new sign-in.
        if (!dto.IsActive || !string.IsNullOrEmpty(dto.Password))
        {
            await _sessions.EndAllAsync(id, ct);
        }
    }

    public async Task DeleteAsync(int id, int currentUserId, CancellationToken ct)
    {
        if (id == currentUserId)
        {
            throw AppException.BadRequest("You cannot delete your own account.");
        }

        await _users.DeleteAsync(await GetAsync(id, ct), ct);
    }

    private async Task<User> GetAsync(int id, CancellationToken ct) =>
        await _users.GetByIdAsync(id, ct) ?? throw AppException.NotFound("This user no longer exists.");

    private async Task EnsureEmailIsFreeAsync(string email, int ownerId, CancellationToken ct)
    {
        var existing = await _users.GetByEmailAsync(User.NormalizeEmail(email), ct);
        if (existing is not null && existing.Id != ownerId)
        {
            throw AppException.Conflict("Another user already has this email.");
        }
    }
}
