namespace vrsss.Api.Entities;

/// <summary>A job seeker with a website account. Separate from the team: a candidate never opens admin pages.</summary>
public class Candidate
{
    public const int MaxFailedLogins = 5;
    public static readonly TimeSpan LockTime = TimeSpan.FromMinutes(15);

    public int CandidateId { get; set; }
    public string FullName { get; set; } = "";

    /// <summary>Stored in lower case.</summary>
    public string Email { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    /// <summary>As the candidate typed it.</summary>
    public string Password { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public int FailedLogins { get; private set; }
    public DateTimeOffset? LockedUntil { get; private set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public bool IsLocked(DateTimeOffset now) => LockedUntil > now;

    public void RecordFailedLogin(DateTimeOffset now)
    {
        FailedLogins++;
        if (FailedLogins >= MaxFailedLogins)
        {
            LockedUntil = now + LockTime;
            FailedLogins = 0;
        }
    }

    public void RecordLogin()
    {
        FailedLogins = 0;
        LockedUntil = null;
    }
}
