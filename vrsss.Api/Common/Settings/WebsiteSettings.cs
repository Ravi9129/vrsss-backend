namespace vrsss.Api.Common.Settings;

/// <summary>Where the website runs, for the links in emails.</summary>
public class WebsiteSettings
{
    private readonly string _url;

    public WebsiteSettings(IConfiguration configuration)
    {
        _url = (configuration["Website:Url"] ?? "http://localhost:4200").TrimEnd('/');
    }

    public string LinkTo(string path) => _url + path;
}
