using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Workers;

/// <summary>Looks for waiting emails every few seconds while the API runs.</summary>
public class EmailWorker : BackgroundService
{
    private static readonly TimeSpan Pause = TimeSpan.FromSeconds(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailWorker> _logger;

    public EmailWorker(IServiceScopeFactory scopeFactory, ILogger<EmailWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Pause);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<IEmailQueueService>().SendDueAsync(stoppingToken);
            }
            catch (Exception error) when (!stoppingToken.IsCancellationRequested)
            {
                // Such as a database that is restarting. The next round tries again.
                _logger.LogError(error, "The waiting emails could not be read");
            }
        }
    }
}
