using Microsoft.Extensions.DependencyInjection;
using vrsss.Application.Factories;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Services;
using vrsss.Application.Services;

namespace vrsss.Application;

public static class DependencyInjection
{
    /// <summary>Registers the services and factories.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services
            .AddScoped<IAuthService, AuthService>()
            .AddScoped<ISessionService, SessionService>()
            .AddScoped<IAccountService, AccountService>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<ICityService, CityService>()
            .AddScoped<IJobService, JobService>()
            .AddScoped<IApplicationService, ApplicationService>()
            .AddSingleton<IResumeService, ResumeService>()
            .AddScoped<IEnquiryService, EnquiryService>()
            .AddSingleton<IUserFactory, UserFactory>()
            .AddSingleton<IJobFactory, JobFactory>()
            .AddSingleton<IApplicationFactory, ApplicationFactory>()
            .AddSingleton<IEnquiryFactory, EnquiryFactory>();
}
