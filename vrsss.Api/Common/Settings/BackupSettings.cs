namespace vrsss.Api.Common.Settings;

/// <summary>The daily database backup, from "Backup" in the settings.</summary>
public class BackupSettings
{
    public BackupSettings(IConfiguration configuration, IHostEnvironment environment)
    {
        IsEnabled = configuration.GetValue("Backup:Enabled", true);
        Folder = Path.Combine(environment.ContentRootPath, configuration["Backup:Folder"] ?? "Backups");
        KeepDays = configuration.GetValue("Backup:KeepDays", 14);
        PgDumpPath = configuration["Backup:PgDumpPath"] is { Length: > 0 } path ? path : FindPgDump();
    }

    public bool IsEnabled { get; }
    public string Folder { get; }
    public int KeepDays { get; }

    /// <summary>The backup program of PostgreSQL. It must not be older than the server.</summary>
    public string PgDumpPath { get; }

    private static string FindPgDump()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "PostgreSQL");
        var installed = Directory.Exists(root)
            ? Directory.GetDirectories(root)
                .OrderByDescending(folder => int.TryParse(Path.GetFileName(folder), out var version) ? version : 0)
                .Select(folder => Path.Combine(folder, "bin", "pg_dump.exe"))
                .FirstOrDefault(File.Exists)
            : null;
        return installed ?? "pg_dump";
    }
}
