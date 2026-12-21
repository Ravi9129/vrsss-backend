using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Application.Services;

public class UserService(IUserRepository users, IUnitOfWork unitOfWork, IUserFactory factory) : IUserService
{
    public async Task<User?> FindActiveAsync(int id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) is { IsActive: true } user ? user : null;

    public async Task<List<UserDto>> ListAsync(CancellationToken ct) =>
        (await users.ListAsync(ct)).ConvertAll(UserDto.From);

    public async Task CreateAsync(SaveUserDto dto, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(dto.Password))
        {
            throw AppException.BadRequest("Enter a password for the new user.");
        }

        await EnsureEmailIsFreeAsync(dto.Email, 0, ct);
        users.Add(factory.Create(dto));
        await unitOfWork.SaveChangesAsync(ct);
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
        factory.Apply(user, dto);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, int currentUserId, CancellationToken ct)
    {
        if (id == currentUserId)
        {
            throw AppException.BadRequest("You cannot delete your own account.");
        }

        users.Remove(await GetAsync(id, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<User> GetAsync(int id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw AppException.NotFound("This user no longer exists.");

    private async Task EnsureEmailIsFreeAsync(string email, int ownerId, CancellationToken ct)
    {
        var existing = await users.GetByEmailAsync(User.NormalizeEmail(email), ct);
        if (existing is not null && existing.Id != ownerId)
        {
            throw AppException.Conflict("Another user already has this email.");
        }
    }
}
