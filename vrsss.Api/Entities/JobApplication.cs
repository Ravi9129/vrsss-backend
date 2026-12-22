using vrsss.Api.Common.Exceptions;

namespace vrsss.Api.Entities;

public class JobApplication
{
    public int JobApplicationId { get; set; }

    /// <summary>Empty for a general application.</summary>
    public int? JobId { get; set; }
    public Job? Job { get; set; }

    /// <summary>The role as the applicant saw or typed it.</summary>
    public string RoleTitle { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string PrimarySkills { get; set; } = "";
    public string SecondarySkills { get; set; } = "";
    public string HighestEducation { get; set; } = "";
    public int CityId { get; set; }
    public City City { get; set; } = null!;

    /// <summary>File name chosen by the applicant.</summary>
    public string ResumeName { get; set; } = "";
    public Resume? Resume { get; set; }

    /// <summary>A value of the ApplicationStatus job master, copied so that renaming the value never changes the past.</summary>
    public string StatusName { get; set; } = "";
    public DateTimeOffset? StatusUpdatedAt { get; set; }
    public List<ApplicationStatusChange> StatusChanges { get; set; } = [];

    /// <summary>From the candidate's profile; empty for a visitor without an account.</summary>
    public decimal? ExperienceYears { get; set; }
    public int? NoticePeriodDays { get; set; }
    public string ExpectedCtc { get; set; } = "";

    /// <summary>Set when the candidate took the application back.</summary>
    public DateTimeOffset? WithdrawnAt { get; set; }

    /// <summary>The team member responsible for the candidate; without one, the recruiter of the job.</summary>
    public int? RecruiterId { get; set; }
    public User? Recruiter { get; set; }

    /// <summary>Set when the applicant was signed in; they can then follow the status.</summary>
    public int? CandidateId { get; set; }
    public Candidate? Candidate { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>No status, interview or offer can follow after the candidate took the application back.</summary>
    public void EnsureNotWithdrawn()
    {
        if (WithdrawnAt is not null)
        {
            throw AppException.Conflict("The candidate took this application back.");
        }
    }

    /// <summary>The status that a new application gets.</summary>
    public void StartAt(string statusName)
    {
        StatusName = statusName;
        StatusChanges.Add(new ApplicationStatusChange { StatusName = statusName });
    }

    /// <summary>Changes the status and adds the step to the history.</summary>
    public void MoveTo(string statusName, DateTimeOffset now)
    {
        StatusName = statusName;
        StatusUpdatedAt = now;
        StatusChanges.Add(new ApplicationStatusChange { StatusName = statusName, ChangedAt = now });
    }
}
