using vrsss.Application.DTOs.Users;

namespace vrsss.Application.Interfaces.Services;

public interface IUserService
{
    Task<List<UserDto>> ListAsync(CancellationToken ct);
    Task CreateAsync(SaveUserDto dto, CancellationToken ct);
    Task UpdateAsync(int id, SaveUserDto dto, int currentUserId, CancellationToken ct);
    Task DeleteAsync(int id, int currentUserId, CancellationToken ct);
}
