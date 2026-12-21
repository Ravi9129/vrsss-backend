namespace vrsss.Application.DTOs.Applications;

public class SubmitApplicationDto
{
    public string? JobCode { get; set; }
    public string? RoleTitle { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string PrimarySkills { get; set; } = "";
    public string? SecondarySkills { get; set; }
    public string HighestEducation { get; set; } = "";
    public int CityId { get; set; }
    public string ResumeName { get; set; } = "";
    public Stream Resume { get; set; } = null!;
    public string? BotCheck { get; set; }
}
