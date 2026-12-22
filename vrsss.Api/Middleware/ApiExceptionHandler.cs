using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;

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
            // Someone else deleted the record in the meantime.
            DbUpdateConcurrencyException => (StatusCodes.Status404NotFound, "This record no longer exists."),
            // Two requests saved the same email or city at the same moment.
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } =>
                (StatusCodes.Status409Conflict, "This record already exists."),
            // A job or application took the city while it was being deleted.
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation } } =>
                (StatusCodes.Status409Conflict, "Another record uses this one, so it cannot be changed."),
            // PostgreSQL cannot store the character with the number zero, which no keyboard types.
            PostgresException { SqlState: PostgresErrorCodes.CharacterNotInRepertoire }
                or DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.CharacterNotInRepertoire } } =>
                (StatusCodes.Status400BadRequest, "The text has a character that cannot be saved."),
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
