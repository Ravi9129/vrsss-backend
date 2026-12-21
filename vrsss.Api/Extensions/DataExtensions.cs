using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Data.Seeding;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Repositories;

namespace vrsss.Api.Extensions;

public static class DataExtensions
{
    /// <summary>Registers the database, repositories and start-up data.</summary>
    public static IServiceCollection AddData(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("Default")))
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<ISessionRepository, SessionRepository>()
            .AddScoped<ICityRepository, CityRepository>()
            .AddScoped<IJobRepository, JobRepository>()
            .AddScoped<IApplicationRepository, ApplicationRepository>()
            .AddScoped<IEnquiryRepository, EnquiryRepository>()
            .AddScoped<IDataSeeder, CitySeeder>()
            .AddScoped<IDataSeeder, AdminSeeder>()
            .AddScoped<DatabaseInitializer>();
}
