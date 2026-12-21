using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Repositories;

public interface ISessionRepository : IRepository<UserSession>
{
    /// <summary>The running session with its user, or null when it ended.</summary>
    Task<UserSession?> GetRunningAsync(int id, int userId, CancellationToken ct);

    /// <summary>Finds a session by its current or its previous token.</summary>
    Task<UserSession?> GetByTokenHashAsync(string hash, CancellationToken ct);

    /// <summary>Swaps the token in one step. False when another request used it first.</summary>
    Task<bool> TryRotateAsync(UserSession session, string newHash, DateTimeOffset expiresAt, CancellationToken ct);
    Task DeleteForUserAsync(int userId, CancellationToken ct);
    Task DeleteExpiredAsync(int userId, CancellationToken ct);
}
