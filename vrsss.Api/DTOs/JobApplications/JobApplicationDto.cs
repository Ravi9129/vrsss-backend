namespace vrsss.Api.DTOs.JobApplications;

public class JobApplicationDto
{
    public int JobApplicationId { get; set; }

    /// <summary>Public job code such as JOB-1003; empty for a general application.</summary>
    public string JobCode { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string PrimarySkills { get; set; } = "";
    public string SecondarySkills { get; set; } = "";
    public string HighestEducation { get; set; } = "";
    public string CityName { get; set; } = "";
    public string ResumeName { get; set; } = "";
    public DateTimeOffset SubmittedAt { get; set; }

    /// <summary>A value of the ApplicationStatus job master; empty when no status was set up yet.</summary>
    public string StatusName { get; set; } = "";
    public DateTimeOffset? StatusUpdatedAt { get; set; }

    /// <summary>True when the applicant was signed in and can follow the status on the website.</summary>
    public bool HasCandidateAccount { get; set; }
}
