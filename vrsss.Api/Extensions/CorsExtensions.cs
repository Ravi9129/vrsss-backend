namespace vrsss.Api.Extensions;

public static class CorsExtensions
{
    /// <summary>Lets the websites listed under "Cors:Origins" call the API.</summary>
    public static IServiceCollection AddWebsiteCors(this IServiceCollection services, IConfiguration configuration) =>
        services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
            .AllowAnyHeader()
            .AllowAnyMethod()));
}
