namespace vrsss.Api.Common.Constants;

/// <summary>Names of the sign-in rules on the endpoints.</summary>
public static class AuthPolicies
{
    /// <summary>A candidate signed in on the website. Team tokens do not pass it.</summary>
    public const string Candidate = "candidate";

    /// <summary>Claim of a team token: the id of its sign-in session.</summary>
    public const string TeamClaim = "sid";

    /// <summary>Claim of a candidate token: the candidate id.</summary>
    public const string CandidateClaim = "cid";
}
