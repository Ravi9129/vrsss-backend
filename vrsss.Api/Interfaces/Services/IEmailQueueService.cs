namespace vrsss.Api.Interfaces.Services;

/// <summary>Sends the emails that wait in the database.</summary>
public interface IEmailQueueService
{
    Task SendDueAsync(CancellationToken ct);
}
