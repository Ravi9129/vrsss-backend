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

    /// <summary>The rest of the profile is used for one-click applications and job alerts.</summary>
    public string PrimarySkills { get; set; } = "";
    public string SecondarySkills { get; set; } = "";
    public string HighestEducation { get; set; } = "";
    public int? CityId { get; set; }
    public City? City { get; set; }
    public decimal? ExperienceYears { get; set; }
    public int? NoticePeriodDays { get; set; }
    public string ExpectedCtc { get; set; } = "";
    public bool WantsJobAlerts { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Everything that an application needs, apart from the resume.</summary>
    public bool HasFullProfile => CityId is not null && PrimarySkills.Length > 0 && HighestEducation.Length > 0;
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
