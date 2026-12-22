using Microsoft.EntityFrameworkCore;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

public class EmailQueueTests(ApiFactory api) : ApiTest(api)
{
    [Fact]
    public async Task A_failed_email_waits_is_sent_later_and_goes_out_only_once()
    {
        var id = await AddAsync(DateTimeOffset.UtcNow);
        Api.EmailSender.Fails = true;
        try
        {
            await Api.SendEmailsAsync();
        }
        finally
        {
            Api.EmailSender.Fails = false;
        }
        var failed = await FindAsync(id);
        Assert.Equal((EmailStatus.Pending, 1, "The mail server is down."), (failed.Status, failed.Attempts, failed.LastError));
        Assert.True(failed.NextAttemptAt > DateTimeOffset.UtcNow);

        await Api.WithDbAsync(db => db.EmailMessages.Where(email => email.EmailMessageId == id)
            .ExecuteUpdateAsync(update => update.SetProperty(email => email.NextAttemptAt, DateTimeOffset.UtcNow)));
        await Api.SendEmailsAsync();
        await Api.SendEmailsAsync();

        Assert.Single(Api.EmailSender.Sent, sent => sent.EmailMessageId == id);
        var sent = await FindAsync(id);
        Assert.Equal((EmailStatus.Sent, ""), (sent.Status, sent.Body));
    }

    [Fact]
    public async Task An_email_from_two_days_ago_is_not_sent_any_more()
    {
        var id = await AddAsync(DateTimeOffset.UtcNow.AddDays(-2));
        await Api.SendEmailsAsync();
        Assert.Equal(EmailStatus.Failed, (await FindAsync(id)).Status);
        Assert.DoesNotContain(Api.EmailSender.Sent, sent => sent.EmailMessageId == id);
    }

    private async Task<int> AddAsync(DateTimeOffset createdAt)
    {
        var email = new EmailMessage { ToEmail = NewEmail(), Subject = "Test", Body = "Text", CreatedAt = createdAt };
        await Api.WithDbAsync(db =>
        {
            db.EmailMessages.Add(email);
            return db.SaveChangesAsync();
        });
        return email.EmailMessageId;
    }

    private Task<EmailMessage> FindAsync(int id) =>
        Api.QueryAsync(db => db.EmailMessages.AsNoTracking().SingleAsync(email => email.EmailMessageId == id));
}
