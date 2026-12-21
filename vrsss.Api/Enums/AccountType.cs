namespace vrsss.Api.Enums;

/// <summary>Who signed in on the one sign-in page.</summary>
public enum AccountType
{
    /// <summary>The administrator or a team member; opens the admin pages.</summary>
    Team,

    /// <summary>A job seeker; follows their applications on the website.</summary>
    Candidate
}
