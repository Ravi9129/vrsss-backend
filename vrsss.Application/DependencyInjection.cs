using Microsoft.Extensions.DependencyInjection;

namespace vrsss.Application;

public static class DependencyInjection
{
    /// <summary>Registers use-case services from the Features folder.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
