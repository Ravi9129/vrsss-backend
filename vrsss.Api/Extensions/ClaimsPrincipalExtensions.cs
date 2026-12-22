using System.Security.Claims;
using vrsss.Api.Common.Exceptions;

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

    /// <summary>For endpoints marked with RequireCandidate.</summary>
    public static int RequireCandidateId(this ClaimsPrincipal user) =>
        user.CandidateId() ?? throw AppException.Unauthorized("Please sign in again.");

    private static int Number(this ClaimsPrincipal user, string claim) =>
        int.TryParse(user.FindFirstValue(claim), out var value) ? value : 0;
}
