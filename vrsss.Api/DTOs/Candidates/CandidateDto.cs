namespace vrsss.Api.DTOs.Candidates;

public class CandidateDto
{
    public int CandidateId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string PrimarySkills { get; set; } = "";
    public string SecondarySkills { get; set; } = "";
    public string HighestEducation { get; set; } = "";
    public int? CityId { get; set; }
    public decimal? ExperienceYears { get; set; }
    public int? NoticePeriodDays { get; set; }
    public string ExpectedCtc { get; set; } = "";
    public bool WantsJobAlerts { get; set; }
}
