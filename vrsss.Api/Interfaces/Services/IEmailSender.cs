using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Services;

public interface IEmailSender
{
    /// <summary>False when no mail account is set up.</summary>
    bool IsConfigured { get; }
    Task SendAsync(EmailMessage email, CancellationToken ct);
}
