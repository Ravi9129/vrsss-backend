using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Middleware;
using vrsss.Application.Common.Models;
using vrsss.Infrastructure.Security;

namespace vrsss.Api.Extensions;

public static class ApiServiceExtensions
{
    /// <summary>Limit for endpoints that anyone on the internet can post to.</summary>
    public const string PublicPostLimit = "public-post";

    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenApi();
        services.AddExceptionHandler<ApiExceptionHandler>();

        services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
            .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = context =>
            {
                var message = context.ModelState.Values
                    .SelectMany(entry => entry.Errors)
                    .Select(error => error.ErrorMessage)
                    .FirstOrDefault(text => text.Length > 0);
                return new BadRequestObjectResult(ApiResponse.Fail(message ?? "Please check the form and try again."));
            });

        services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
            .AllowAnyHeader()
            .AllowAnyMethod()));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<JwtSettings>((options, jwt) =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters.ValidIssuer = JwtSettings.Issuer;
                options.TokenValidationParameters.ValidateAudience = false;
                options.TokenValidationParameters.IssuerSigningKey = jwt.SigningKey;
            });
        // Endpoints need a sign-in unless they are marked [AllowAnonymous].
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        var publicPosts = configuration.GetValue("RateLimit:PublicPostsPerMinute", 20);
        services.AddRateLimiter(options =>
        {
            options.AddPolicy(PublicPostLimit, context => RateLimitPartition.GetFixedWindowLimiter(
                $"{context.Connection.RemoteIpAddress}{context.Request.Path}",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = publicPosts, Window = TimeSpan.FromMinutes(1) }));
            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsJsonAsync(
                    ApiResponse.Fail("Too many attempts. Please wait a minute and try again."), ct);
            };
        });

        return services;
    }
}
