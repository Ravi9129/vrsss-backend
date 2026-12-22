using vrsss.Api.Entities;

namespace vrsss.Api.Common.Settings;

/// <summary>The mail account, from "Smtp" in the settings. Without a host, emails wait in the database.</summary>
public class SmtpSettings
{
    public SmtpSettings(IConfiguration configuration)
    {
        Host = configuration["Smtp:Host"] ?? "";
        Port = configuration.GetValue("Smtp:Port", 587);
        User = configuration["Smtp:User"] ?? "";
        Password = configuration["Smtp:Password"] ?? "";
        From = configuration["Smtp:From"] is { Length: > 0 } from ? from : User;
        FromName = configuration["Smtp:FromName"] ?? "VRSSS Careers";
    }

    public string Host { get; }
    public int Port { get; }
    public string User { get; }

    /// <summary>Never in a settings file: user secrets or the Smtp__Password environment variable.</summary>
    public string Password { get; }
    public string From { get; }
    public string FromName { get; }
    public bool IsConfigured => Host.Length > 0 && From.Length > 0;
}
