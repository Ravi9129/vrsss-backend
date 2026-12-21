using vrsss.Api.Middleware;

namespace vrsss.Api.Extensions;

public static class ApiServiceExtensions
{
    /// <summary>Registers everything the API layer needs.</summary>
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddOpenApi()
            .AddExceptionHandler<ApiExceptionHandler>()
            .AddApiControllers()
            .AddWebsiteCors(configuration)
            .AddTokenAuthentication()
            .AddPublicPostLimit(configuration);
}
