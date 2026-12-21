using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Infrastructure.Persistence;
using vrsss.Infrastructure.Persistence.Seeding;
using vrsss.Infrastructure.Repositories;
using vrsss.Infrastructure.Security;

namespace vrsss.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the database, repositories, passwords and sign-in tokens.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<IEnquiryRepository, EnquiryRepository>();

        services.AddScoped<IDataSeeder, CitySeeder>();
        services.AddScoped<IDataSeeder, AdminSeeder>();
        services.AddScoped<DatabaseInitializer>();

        services.AddSingleton<JwtSettings>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<IPasswordService, PasswordService>();

        return services;
    }
}
