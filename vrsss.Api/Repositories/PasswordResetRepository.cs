using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class PasswordResetRepository : IPasswordResetRepository
{
    private readonly AppDbContext _db;

    public PasswordResetRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task ReplaceAsync(PasswordReset reset, CancellationToken ct)
    {
        await _db.PasswordResets
            .Where(item => item.AccountType == reset.AccountType && item.AccountId == reset.AccountId)
            .ExecuteDeleteAsync(ct);
        _db.PasswordResets.Add(reset);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<PasswordReset?> TakeAsync(string tokenHash, CancellationToken ct)
    {
        var reset = await _db.PasswordResets.AsNoTracking().FirstOrDefaultAsync(item => item.TokenHash == tokenHash, ct);
        // The one who deletes the row owns the link, even when it is opened twice at the same moment.
        var deleted = await _db.PasswordResets.Where(item => item.TokenHash == tokenHash).ExecuteDeleteAsync(ct);
        return deleted == 1 && reset?.ExpiresAt > DateTimeOffset.UtcNow ? reset : null;
    }
}
