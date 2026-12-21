using Microsoft.EntityFrameworkCore;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Domain.Entities;
using vrsss.Infrastructure.Persistence;

namespace vrsss.Infrastructure.Repositories;

public class SessionRepository : Repository<UserSession>, ISessionRepository
{
    public SessionRepository(AppDbContext db)
        : base(db)
    {
    }

    public Task<UserSession?> GetRunningAsync(int id, int userId, CancellationToken ct) =>
        Set.Include(session => session.User).FirstOrDefaultAsync(
            session => session.Id == id && session.UserId == userId && session.ExpiresAt > DateTimeOffset.UtcNow, ct);

    public Task<UserSession?> GetByTokenHashAsync(string hash, CancellationToken ct) =>
        Set.AsNoTracking().Include(session => session.User).FirstOrDefaultAsync(
            session => session.TokenHash == hash || session.PreviousTokenHash == hash, ct);

    public async Task<bool> TryRotateAsync(
        UserSession session, string newHash, DateTimeOffset expiresAt, CancellationToken ct) =>
        await Set.Where(item => item.Id == session.Id && item.TokenHash == session.TokenHash)
            .ExecuteUpdateAsync(set => set
                .SetProperty(item => item.PreviousTokenHash, session.TokenHash)
                .SetProperty(item => item.TokenHash, newHash)
                .SetProperty(item => item.ExpiresAt, expiresAt), ct) == 1;

    public Task DeleteForUserAsync(int userId, CancellationToken ct) =>
        Set.Where(session => session.UserId == userId).ExecuteDeleteAsync(ct);

    public Task DeleteExpiredAsync(int userId, CancellationToken ct) =>
        Set.Where(session => session.UserId == userId && session.ExpiresAt <= DateTimeOffset.UtcNow)
            .ExecuteDeleteAsync(ct);
}
