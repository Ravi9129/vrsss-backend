using System.ComponentModel.DataAnnotations;
using vrsss.Application.DTOs.Applications;

namespace vrsss.Api.Models;

/// <summary>Fields of the Apply Job form on the website. It lives here because IFormFile is a web type.</summary>
public class ApplicationForm
{
    /// <summary>Public job code; empty for a general application.</summary>
    public string? JobId { get; set; }
    [MaxLength(200)] public string? JobTitle { get; set; }
    [Required, MaxLength(150)] public string FullName { get; set; } = "";
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = "";
    [Required, RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a 10-digit mobile number.")]
    public string MobileNumber { get; set; } = "";
    [Required, MaxLength(1000)] public string PrimarySkills { get; set; } = "";
    [MaxLength(1000)] public string? SecondarySkills { get; set; }
    [Required, MaxLength(100)] public string HighestEducation { get; set; } = "";
    public int CityId { get; set; }
    [Required(ErrorMessage = "Resume is required.")] public IFormFile Resume { get; set; } = null!;
    public string? BotCheck { get; set; }

    public SubmitApplicationDto ToDto(Stream resume) => new()
    {
        JobCode = JobId,
        RoleTitle = JobTitle,
        FullName = FullName,
        Email = Email,
        MobileNumber = MobileNumber,
        PrimarySkills = PrimarySkills,
        SecondarySkills = SecondarySkills,
        HighestEducation = HighestEducation,
        CityId = CityId,
        ResumeName = Resume.FileName,
        Resume = resume,
        BotCheck = BotCheck
    };
}
