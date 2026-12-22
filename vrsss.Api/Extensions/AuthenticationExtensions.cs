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
                // A browser cannot add a header to a live connection, so it sends the token in the address.
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                        {
                            context.Token = context.Request.Query["access_token"];
                        }
                        return Task.CompletedTask;
                    }
                };
            });
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireClaim(AuthPolicies.TeamClaim).Build())
            .AddPolicy(AuthPolicies.Candidate, policy => policy.RequireAuthenticatedUser().RequireClaim(AuthPolicies.CandidateClaim))
            .AddPolicy(AuthPolicies.AnyAccount, policy => policy.RequireAuthenticatedUser()
                .RequireAssertion(context => context.User.HasClaim(claim => claim.Type is AuthPolicies.TeamClaim or AuthPolicies.CandidateClaim)));
        return services;
    }
}
