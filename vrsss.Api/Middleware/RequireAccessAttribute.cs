using Microsoft.AspNetCore.Mvc.Filters;
using vrsss.Api.Extensions;
using vrsss.Application.Common.Exceptions;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Enums;

namespace vrsss.Api.Middleware;

/// <summary>
/// Checks the signed-in user's current access in the database, so removing a user
/// or their access takes effect at once. Without a page, only admins are allowed.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireAccessAttribute(string? page = null, AccessAction action = AccessAction.Read)
    : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var http = context.HttpContext;
        var user = await http.RequestServices.GetRequiredService<ISessionService>()
            .GetUserAsync(http.User.Id(), http.User.SessionId(), http.RequestAborted)
            ?? throw AppException.Unauthorized("Please sign in again.");

        if (user.MustChangePassword)
        {
            throw AppException.Forbidden("Change your password to continue.");
        }
        if (page is null ? user.Role != UserRole.Admin : !user.Can(page, action))
        {
            throw AppException.Forbidden("You do not have access to this action.");
        }
    }
}
