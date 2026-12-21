using System.Security.Claims;

namespace vrsss.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id of the signed-in user, or 0.</summary>
    public static int UserId(this ClaimsPrincipal user) => user.Number("sub");

    /// <summary>Id of the sign-in the request belongs to, or 0.</summary>
    public static int SessionId(this ClaimsPrincipal user) => user.Number("sid");

    /// <summary>Id of the signed-in candidate, or null for a visitor or a team member.</summary>
    public static int? CandidateId(this ClaimsPrincipal user) =>
        user.Number("cid") is > 0 and var candidateId ? candidateId : null;

    private static int Number(this ClaimsPrincipal user, string claim) =>
        int.TryParse(user.FindFirstValue(claim), out var value) ? value : 0;
}
