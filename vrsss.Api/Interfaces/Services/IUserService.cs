using vrsss.Api.DTOs.Users;

namespace vrsss.Api.Interfaces.Services;

public interface IUserService
{
    Task<List<UserDto>> ListAsync(CancellationToken ct);
    Task CreateAsync(SaveUserDto dto, CancellationToken ct);
    Task UpdateAsync(int userId, SaveUserDto dto, int currentUserId, CancellationToken ct);
    Task DeleteAsync(int userId, int currentUserId, CancellationToken ct);
}
