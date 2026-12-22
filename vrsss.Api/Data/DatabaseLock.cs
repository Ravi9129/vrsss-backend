using Microsoft.EntityFrameworkCore;
using vrsss.Api.Interfaces.Data;

namespace vrsss.Api.Data;

/// <summary>Uses a lock of PostgreSQL, so it also works when the API runs more than once.</summary>
public class DatabaseLock : IDatabaseLock
{
    private readonly AppDbContext _db;

    public DatabaseLock(AppDbContext db)
    {
        _db = db;
    }

    public async Task RunAloneAsync(string key, Func<Task> work, CancellationToken ct)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        // Released by the end of the transaction, also when the work fails.
        await _db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
        await work();
        await transaction.CommitAsync(ct);
    }
}
