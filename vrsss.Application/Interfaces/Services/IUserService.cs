using vrsss.Application.DTOs;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Services;

public interface IUserService
{
    /// <summary>The user, or null when they were deleted or made inactive.</summary>
    Task<User?> FindActiveAsync(int id, CancellationToken ct);
    Task<List<UserDto>> ListAsync(CancellationToken ct);
    Task CreateAsync(SaveUserDto dto, CancellationToken ct);
    Task UpdateAsync(int id, SaveUserDto dto, int currentUserId, CancellationToken ct);
    Task DeleteAsync(int id, int currentUserId, CancellationToken ct);
}
