using vrsss.Api.Factories;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Security;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Security;
using vrsss.Api.Services;

namespace vrsss.Api.Extensions;

public static class ServiceExtensions
{
    /// <summary>Registers the services, factories, passwords and sign-in tokens.</summary>
    public static IServiceCollection AddServices(this IServiceCollection services) =>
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
            .AddSingleton<IEnquiryFactory, EnquiryFactory>()
            .AddSingleton<JwtSettings>()
            .AddSingleton<ITokenService, TokenService>()
            .AddSingleton<IPasswordService, PasswordService>();
}
