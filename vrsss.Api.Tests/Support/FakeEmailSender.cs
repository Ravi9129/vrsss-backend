using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Tests.Support;

/// <summary>Keeps the emails instead of sending them.</summary>
public class FakeEmailSender : IEmailSender
{
    public List<EmailMessage> Sent { get; } = [];
    public bool Fails { get; set; }
    public bool IsConfigured => true;

    public Task SendAsync(EmailMessage email, CancellationToken ct)
    {
        if (Fails)
        {
            throw new InvalidOperationException("The mail server is down.");
        }
        Sent.Add(email);
        return Task.CompletedTask;
    }
}
