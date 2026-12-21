using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace vrsss.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the database, repositories and external services.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services;
    }
}
