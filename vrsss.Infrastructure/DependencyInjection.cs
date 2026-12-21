using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Infrastructure.Persistence;
using vrsss.Infrastructure.Repositories;
using vrsss.Infrastructure.Security;
using vrsss.Infrastructure.Storage;

namespace vrsss.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the database, repositories, sign-in tokens and file storage.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<IEnquiryRepository, EnquiryRepository>();
        services.AddScoped<DatabaseInitializer>();

        services.AddSingleton<JwtSettings>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<IResumeStorage>(new LocalResumeStorage(
            Path.Combine(contentRootPath, configuration["Storage:ResumeFolder"] ?? "App_Data/resumes")));

        return services;
    }
}
