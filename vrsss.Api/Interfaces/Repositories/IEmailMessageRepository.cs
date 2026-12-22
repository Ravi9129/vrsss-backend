using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IEmailMessageRepository
{
    Task AddAsync(IReadOnlyCollection<EmailMessage> emails, CancellationToken ct);

    /// <summary>Emails whose time has come, oldest first.</summary>
    Task<List<EmailMessage>> ListDueAsync(DateTimeOffset now, int limit, CancellationToken ct);

    /// <summary>Takes one email for sending. False when another server was faster, so nobody gets it twice.</summary>
    Task<bool> TryClaimAsync(EmailMessage email, DateTimeOffset nextAttemptAt, CancellationToken ct);
    Task MarkSentAsync(int emailMessageId, DateTimeOffset sentAt, CancellationToken ct);
    Task MarkErrorAsync(int emailMessageId, string error, bool isFinal, CancellationToken ct);
}
