using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

/// <summary>An email waiting to be sent, so a slow mail server never holds up a request and nothing is lost.</summary>
public class EmailMessage
{
    public const int MaxAttempts = 5;

    /// <summary>An older email is not sent any more: yesterday's interview time helps nobody.</summary>
    public static readonly TimeSpan MaxAge = TimeSpan.FromHours(24);

    public int EmailMessageId { get; set; }
    public string ToEmail { get; set; } = "";
    public string Subject { get; set; } = "";

    /// <summary>Emptied after sending, because it can hold a password reset link.</summary>
    public string Body { get; set; } = "";
    public EmailStatus Status { get; set; } = EmailStatus.Pending;
    public int Attempts { get; set; }
    public DateTimeOffset NextAttemptAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? SentAt { get; set; }
    public string LastError { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
