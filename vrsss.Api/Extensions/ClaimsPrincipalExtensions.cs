using System.Security.Claims;

namespace vrsss.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id of the signed-in user, or 0.</summary>
    public static int Id(this ClaimsPrincipal user) => user.Number("sub");

    /// <summary>Id of the sign-in the request belongs to, or 0.</summary>
    public static int SessionId(this ClaimsPrincipal user) => user.Number("sid");

    private static int Number(this ClaimsPrincipal user, string claim) =>
        int.TryParse(user.FindFirstValue(claim), out var value) ? value : 0;
}
