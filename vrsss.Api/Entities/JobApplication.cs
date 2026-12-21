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

    /// <summary>Set when the applicant was signed in; they can then follow the status.</summary>
    public int? CandidateId { get; set; }
    public Candidate? Candidate { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
