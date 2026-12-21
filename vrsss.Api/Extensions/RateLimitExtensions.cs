using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Application.Common.Models;

namespace vrsss.Api.Extensions;

public static class RateLimitExtensions
{
    /// <summary>Limit for endpoints that anyone on the internet can post to.</summary>
    public const string PublicPostLimit = "public-post";

    public static IServiceCollection AddPublicPostLimit(this IServiceCollection services, IConfiguration configuration)
    {
        var postsPerMinute = configuration.GetValue("RateLimit:PublicPostsPerMinute", 20);
        return services.AddRateLimiter(options =>
        {
            options.AddPolicy(PublicPostLimit, context => RateLimitPartition.GetFixedWindowLimiter(
                $"{context.Connection.RemoteIpAddress}{context.Request.Path}",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = postsPerMinute, Window = TimeSpan.FromMinutes(1) }));
            options.OnRejected = RejectAsync;
        });
    }

    private static async ValueTask RejectAsync(OnRejectedContext context, CancellationToken ct)
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsJsonAsync(
            ApiResponse.Fail("Too many attempts. Please wait a minute and try again."), ct);
    }
}
