using vrsss.Api.Interfaces.Security;
using vrsss.Api.Security;

namespace vrsss.Api.Extensions;

public static class SecurityExtensions
{
    /// <summary>Password hashing and sign-in tokens.</summary>
    public static IServiceCollection AddSecurity(this IServiceCollection services) =>
        services
            .AddScoped<CurrentUser>()
            .AddSingleton<JwtSettings>()
            .AddSingleton<ITokenService, TokenService>()
            .AddSingleton<IPasswordService, PasswordService>();
}
