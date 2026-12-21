using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class UserSessionRepository : IUserSessionRepository
{
    private readonly AppDbContext _db;

    public UserSessionRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<UserSession?> GetRunningAsync(int userSessionId, int userId, CancellationToken ct) =>
        _db.UserSessions.Include(session => session.User).FirstOrDefaultAsync(
            session => session.UserSessionId == userSessionId && session.UserId == userId
                && session.ExpiresAt > DateTimeOffset.UtcNow, ct);

    public Task<UserSession?> GetByTokenHashAsync(string hash, CancellationToken ct) =>
        _db.UserSessions.AsNoTracking().Include(session => session.User).FirstOrDefaultAsync(
            session => session.TokenHash == hash || session.PreviousTokenHash == hash, ct);

    public async Task<bool> TryRotateAsync(
        UserSession session, string newHash, DateTimeOffset expiresAt, CancellationToken ct) =>
        await _db.UserSessions.Where(item => item.UserSessionId == session.UserSessionId && item.TokenHash == session.TokenHash)
            .ExecuteUpdateAsync(set => set
                .SetProperty(item => item.PreviousTokenHash, session.TokenHash)
                .SetProperty(item => item.TokenHash, newHash)
                .SetProperty(item => item.ExpiresAt, expiresAt), ct) == 1;

    public Task DeleteForUserAsync(int userId, CancellationToken ct) =>
        _db.UserSessions.Where(session => session.UserId == userId).ExecuteDeleteAsync(ct);

    public Task DeleteExpiredAsync(int userId, CancellationToken ct) =>
        _db.UserSessions.Where(session => session.UserId == userId && session.ExpiresAt <= DateTimeOffset.UtcNow)
            .ExecuteDeleteAsync(ct);

    public Task AddAsync(UserSession session, CancellationToken ct)
    {
        _db.UserSessions.Add(session);
        return _db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(UserSession session, CancellationToken ct)
    {
        _db.UserSessions.Remove(session);
        return _db.SaveChangesAsync(ct);
    }
}
