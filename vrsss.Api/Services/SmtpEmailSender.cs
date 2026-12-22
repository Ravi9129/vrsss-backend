using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using vrsss.Api.Common.Settings;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly SmtpSettings _settings;

    public SmtpEmailSender(SmtpSettings settings)
    {
        _settings = settings;
    }

    public bool IsConfigured => _settings.IsConfigured;

    public async Task SendAsync(EmailMessage email, CancellationToken ct)
    {
        using var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.From));
        message.To.Add(MailboxAddress.Parse(email.ToEmail));
        message.Subject = email.Subject;
        message.Body = new TextPart("plain") { Text = email.Body };

        using var client = new SmtpClient { Timeout = 30_000 };
        await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.Auto, ct);
        if (_settings.User.Length > 0)
        {
            await client.AuthenticateAsync(_settings.User, _settings.Password, ct);
        }
        await client.SendAsync(new SendRequest(message), ct);
        await client.DisconnectAsync(true, ct);
    }
}
