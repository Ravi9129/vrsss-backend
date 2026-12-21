using Microsoft.AspNetCore.Diagnostics;
using vrsss.Application.Common.Exceptions;
using vrsss.Application.Common.Models;

namespace vrsss.Api.Middleware;

/// <summary>Turns every exception into the common response shape without leaking server details.</summary>
public class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, message) = exception switch
        {
            AppException app => (app.StatusCode, app.Message),
            BadHttpRequestException bad => (bad.StatusCode, "The request could not be read."),
            _ => (StatusCodes.Status500InternalServerError, "Something went wrong. Please try again.")
        };

        if (status >= 500)
        {
            _logger.LogError(exception, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
        }

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(ApiResponse.Fail(message), ct);
        return true;
    }
}
