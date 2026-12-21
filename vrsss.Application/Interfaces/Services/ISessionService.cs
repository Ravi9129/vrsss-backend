using vrsss.Application.DTOs.Auth;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Services;

public interface ISessionService
{
    /// <summary>The signed-in user, or null when the session ended or the user may no longer sign in.</summary>
    Task<User?> GetUserAsync(int userId, int sessionId, CancellationToken ct);
    Task<LoginResultDto> StartAsync(User user, CancellationToken ct);
    Task<LoginResultDto> RefreshAsync(string refreshToken, CancellationToken ct);
    Task EndAsync(string refreshToken, CancellationToken ct);
    Task EndAllAsync(int userId, CancellationToken ct);
}
