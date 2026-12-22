using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Jobs;

public class JobDto
{
    public int JobId { get; set; }
    public string JobCode { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public int CityId { get; set; }
    public string CityName { get; set; } = "";

    /// <summary>Empty for an internal VRSSS opening.</summary>
    public int? ClientId { get; set; }
    public string ClientName { get; set; } = "";
    public int Openings { get; set; }
    public int Applicants { get; set; }

    /// <summary>Candidates whose status counts as hired.</summary>
    public int Hired { get; set; }
    public JobStatus Status { get; set; }
    public DateOnly? LastDate { get; set; }

    /// <summary>True when visitors can apply now: open and before the last date.</summary>
    public bool IsAcceptingApplications { get; set; }
    public int? RecruiterId { get; set; }
    public string RecruiterName { get; set; } = "";
    public string Department { get; set; } = "";
    public string EmploymentType { get; set; } = "";
    public string JobDescription { get; set; } = "";
    public string Requirements { get; set; } = "";
    public string Skills { get; set; } = "";
    public string WorkMode { get; set; } = "";
    public string Experience { get; set; } = "";
    public string Salary { get; set; } = "";
    public DateTimeOffset PostedAt { get; set; }
}
