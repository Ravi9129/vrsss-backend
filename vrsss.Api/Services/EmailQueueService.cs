using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class EmailQueueService : IEmailQueueService
{
    private const int BatchSize = 20;

    private readonly IEmailMessageRepository _emailMessageRepository;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<EmailQueueService> _logger;

    public EmailQueueService(
        IEmailMessageRepository emailMessageRepository, IEmailSender emailSender, ILogger<EmailQueueService> logger)
    {
        _emailMessageRepository = emailMessageRepository;
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task SendDueAsync(CancellationToken ct)
    {
        if (!_emailSender.IsConfigured)
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        foreach (var email in await _emailMessageRepository.ListDueAsync(now, BatchSize, ct))
        {
            // Waits 2, 4, 8 and 16 minutes between the attempts.
            var nextAttemptAt = now.AddMinutes(Math.Pow(2, email.Attempts + 1));
            if (await _emailMessageRepository.TryClaimAsync(email, nextAttemptAt, ct))
            {
                await SendAsync(email, now, ct);
            }
        }
    }

    private async Task SendAsync(EmailMessage email, DateTimeOffset now, CancellationToken ct)
    {
        if (email.CreatedAt < now - EmailMessage.MaxAge)
        {
            await _emailMessageRepository.MarkErrorAsync(email.EmailMessageId, "Too old to send.", true, ct);
            return;
        }
        try
        {
            await _emailSender.SendAsync(email, ct);
        }
        catch (Exception error) when (error is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            _logger.LogWarning(error, "Email {EmailMessageId} was not sent", email.EmailMessageId);
            var isFinal = email.Attempts + 1 >= EmailMessage.MaxAttempts;
            await _emailMessageRepository.MarkErrorAsync(email.EmailMessageId, error.Message, isFinal, ct);
            return;
        }
        // It has left: record that even while the server is shutting down, or it would go out twice.
        await _emailMessageRepository.MarkSentAsync(email.EmailMessageId, DateTimeOffset.UtcNow, CancellationToken.None);
    }
}
