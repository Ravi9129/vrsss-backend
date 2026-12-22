using vrsss.Api.Common.Settings;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Services;
using vrsss.Api.Workers;

namespace vrsss.Api.Extensions;

public static class WorkerExtensions
{
    /// <summary>Work that runs beside the requests: sending emails and the daily backup.</summary>
    public static IServiceCollection AddWorkers(this IServiceCollection services) =>
        services
            .AddSingleton<SmtpSettings>()
            .AddSingleton<WebsiteSettings>()
            .AddSingleton<BackupSettings>()
            .AddSingleton<IDatabaseBackupService, DatabaseBackupService>()
            .AddHostedService<EmailWorker>()
            .AddHostedService<DatabaseBackupWorker>();
}
