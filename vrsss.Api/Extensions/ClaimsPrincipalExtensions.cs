using System.Security.Claims;

namespace vrsss.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id of the signed-in user, or 0.</summary>
    public static int Id(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue("sub"), out var id) ? id : 0;
}
