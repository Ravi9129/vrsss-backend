namespace vrsss.Application.DTOs.Applications;

/// <summary>JobId is the public job code, which the admin screens group by.</summary>
public class ApplicationDto
{
    public int Id { get; set; }
    public string JobId { get; set; } = "";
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
}
