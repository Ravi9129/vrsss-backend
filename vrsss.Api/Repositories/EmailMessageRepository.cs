using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class EmailMessageRepository : IEmailMessageRepository
{
    private const int MaxErrorLength = 500;

    private readonly AppDbContext _db;

    public EmailMessageRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task AddAsync(IReadOnlyCollection<EmailMessage> emails, CancellationToken ct)
    {
        _db.EmailMessages.AddRange(emails);
        return _db.SaveChangesAsync(ct);
    }

    public Task<List<EmailMessage>> ListDueAsync(DateTimeOffset now, int limit, CancellationToken ct) =>
        _db.EmailMessages.AsNoTracking()
            .Where(email => email.Status == EmailStatus.Pending && email.NextAttemptAt <= now)
            .OrderBy(email => email.EmailMessageId)
            .Take(limit)
            .ToListAsync(ct);

    public async Task<bool> TryClaimAsync(EmailMessage email, DateTimeOffset nextAttemptAt, CancellationToken ct) =>
        await _db.EmailMessages
            .Where(item => item.EmailMessageId == email.EmailMessageId && item.Status == EmailStatus.Pending
                && item.Attempts == email.Attempts)
            .ExecuteUpdateAsync(update => update
                .SetProperty(item => item.Attempts, email.Attempts + 1)
                .SetProperty(item => item.NextAttemptAt, nextAttemptAt), ct) == 1;

    public Task MarkSentAsync(int emailMessageId, DateTimeOffset sentAt, CancellationToken ct) =>
        _db.EmailMessages.Where(email => email.EmailMessageId == emailMessageId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(email => email.Status, EmailStatus.Sent)
                .SetProperty(email => email.SentAt, sentAt)
                .SetProperty(email => email.LastError, "")
                .SetProperty(email => email.Body, ""), ct);

    public Task MarkErrorAsync(int emailMessageId, string error, bool isFinal, CancellationToken ct)
    {
        var text = error.Length > MaxErrorLength ? error[..MaxErrorLength] : error;
        var status = isFinal ? EmailStatus.Failed : EmailStatus.Pending;
        return _db.EmailMessages.Where(email => email.EmailMessageId == emailMessageId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(email => email.Status, status)
                .SetProperty(email => email.LastError, text), ct);
    }
}
