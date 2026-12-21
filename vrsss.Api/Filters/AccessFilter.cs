using Microsoft.AspNetCore.Mvc.Filters;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Filters;

/// <summary>
/// Checks the signed-in user's current access in the database, so removing a user
/// or their access takes effect at once.
/// </summary>
public class AccessFilter : IAsyncAuthorizationFilter
{
    private readonly ISessionService _sessions;
    private readonly AccessRequirement _requirement;

    public AccessFilter(ISessionService sessions, AccessRequirement requirement)
    {
        _sessions = sessions;
        _requirement = requirement;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var http = context.HttpContext;
        var user = await _sessions.GetUserAsync(http.User.Id(), http.User.SessionId(), http.RequestAborted)
            ?? throw AppException.Unauthorized("Please sign in again.");

        if (user.MustChangePassword)
        {
            throw AppException.Forbidden("Change your password to continue.");
        }

        var allowed = _requirement.Page is { } page
            ? user.Can(page, _requirement.Action)
            : user.Role == UserRole.Admin;
        if (!allowed)
        {
            throw AppException.Forbidden("You do not have access to this action.");
        }
    }
}
