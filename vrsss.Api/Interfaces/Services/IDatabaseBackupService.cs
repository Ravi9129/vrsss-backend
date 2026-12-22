namespace vrsss.Api.Interfaces.Services;

public interface IDatabaseBackupService
{
    /// <summary>Makes today's backup when there is none yet, and deletes the old ones.</summary>
    Task BackUpIfDueAsync(CancellationToken ct);
}
