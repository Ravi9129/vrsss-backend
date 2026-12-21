using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IUserSessionRepository
{
    /// <summary>The running session with its user, or null when it ended.</summary>
    Task<UserSession?> GetRunningAsync(int userSessionId, int userId, CancellationToken ct);

    /// <summary>Finds a session by its current or its previous token.</summary>
    Task<UserSession?> GetByTokenHashAsync(string hash, CancellationToken ct);

    /// <summary>Swaps the token in one step. False when another request used it first.</summary>
    Task<bool> TryRotateAsync(UserSession session, string newHash, DateTimeOffset expiresAt, CancellationToken ct);
    Task DeleteForUserAsync(int userId, CancellationToken ct);
    Task DeleteExpiredAsync(int userId, CancellationToken ct);

    Task AddAsync(UserSession session, CancellationToken ct);
    Task DeleteAsync(UserSession session, CancellationToken ct);
}
