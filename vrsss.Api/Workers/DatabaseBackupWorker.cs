using vrsss.Api.Common.Settings;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Workers;

/// <summary>Checks every hour whether today's backup exists. It runs only while the API runs.</summary>
public class DatabaseBackupWorker : BackgroundService
{
    private static readonly TimeSpan Pause = TimeSpan.FromHours(1);

    private readonly IDatabaseBackupService _databaseBackupService;
    private readonly BackupSettings _settings;
    private readonly ILogger<DatabaseBackupWorker> _logger;

    public DatabaseBackupWorker(
        IDatabaseBackupService databaseBackupService, BackupSettings settings, ILogger<DatabaseBackupWorker> logger)
    {
        _databaseBackupService = databaseBackupService;
        _settings = settings;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_settings.IsEnabled)
        {
            return;
        }
        using var timer = new PeriodicTimer(Pause);
        do
        {
            try
            {
                await _databaseBackupService.BackUpIfDueAsync(stoppingToken);
            }
            catch (Exception error) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(error, "The database backup failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
