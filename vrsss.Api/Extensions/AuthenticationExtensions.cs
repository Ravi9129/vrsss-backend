using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using vrsss.Api.Common.Constants;
using vrsss.Api.Security;

namespace vrsss.Api.Extensions;

public static class AuthenticationExtensions
{
    /// <summary>
    /// Endpoints need a team sign-in unless they are marked [AllowAnonymous] or name the candidate policy.
    /// A candidate token has no session claim, so it never opens a team endpoint.
    /// </summary>
    public static IServiceCollection AddTokenAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<JwtSettings>((options, jwt) =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters.ValidIssuer = JwtSettings.Issuer;
                options.TokenValidationParameters.ValidateAudience = false;
                options.TokenValidationParameters.IssuerSigningKey = jwt.SigningKey;
            });
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireClaim(AuthPolicies.TeamClaim).Build())
            .AddPolicy(AuthPolicies.Candidate, policy => policy.RequireAuthenticatedUser().RequireClaim(AuthPolicies.CandidateClaim));
        return services;
    }
}
