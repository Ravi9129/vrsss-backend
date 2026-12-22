using System.Diagnostics;
using Npgsql;
using vrsss.Api.Common.Models;
using vrsss.Api.Common.Settings;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

/// <summary>Saves the whole database with pg_dump. Restore a file with: pg_restore --clean -d vrsss file.dump</summary>
public class DatabaseBackupService : IDatabaseBackupService
{
    private readonly BackupSettings _settings;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DatabaseBackupService> _logger;

    public DatabaseBackupService(BackupSettings settings, IConfiguration configuration, ILogger<DatabaseBackupService> logger)
    {
        _settings = settings;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task BackUpIfDueAsync(CancellationToken ct)
    {
        var database = new NpgsqlConnectionStringBuilder(_configuration.GetConnectionString("Default"));
        Directory.CreateDirectory(_settings.Folder);
        var file = Path.Combine(_settings.Folder, $"{database.Database}-{IndiaTime.Today():yyyy-MM-dd}.dump");
        if (File.Exists(file))
        {
            return;
        }

        // Finished under another name first, so half a backup never looks like a whole one.
        var unfinished = $"{file}.{Guid.NewGuid():N}.part";
        try
        {
            await RunPgDumpAsync(database, unfinished, ct);
            File.Move(unfinished, file, overwrite: true);
        }
        finally
        {
            File.Delete(unfinished);
        }
        _logger.LogInformation("Database backup saved to {File}", file);
        DeleteOld(database.Database!);
    }

    private async Task RunPgDumpAsync(NpgsqlConnectionStringBuilder database, string file, CancellationToken ct)
    {
        var start = new ProcessStartInfo(_settings.PgDumpPath) { RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        string[] arguments =
        [
            "--format=custom", "--no-password", $"--host={database.Host}", $"--port={database.Port}",
            $"--username={database.Username}", $"--file={file}", database.Database!
        ];
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }
        if (!string.IsNullOrEmpty(database.Password))
        {
            start.Environment["PGPASSWORD"] = database.Password;
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("pg_dump did not start.");
        try
        {
            var errors = await process.StandardError.ReadToEndAsync(ct);
            await process.WaitForExitAsync(ct);
            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException($"pg_dump failed: {errors}");
            }
        }
        catch (OperationCanceledException)
        {
            process.Kill();
            await process.WaitForExitAsync(CancellationToken.None);
            throw;
        }
    }

    private void DeleteOld(string databaseName)
    {
        // The names hold the date, so the newest come last.
        var files = Directory.GetFiles(_settings.Folder, $"{databaseName}-????-??-??.dump").Order().ToList();
        foreach (var file in files.Take(Math.Max(0, files.Count - _settings.KeepDays)))
        {
            File.Delete(file);
        }
    }
}
