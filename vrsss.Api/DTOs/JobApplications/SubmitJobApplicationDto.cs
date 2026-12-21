using System.ComponentModel.DataAnnotations;
using vrsss.Api.Interfaces.Forms;

namespace vrsss.Api.DTOs.JobApplications;

/// <summary>Fields of the Apply Job form on the website.</summary>
public class SubmitJobApplicationDto : IBotCheckedForm
{
    /// <summary>Public job code such as JOB-1003; empty for a general application.</summary>
    public string? JobCode { get; set; }

    [MaxLength(200)]
    public string? JobTitle { get; set; }

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = "";

    [Required]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a 10-digit mobile number.")]
    public string MobileNumber { get; set; } = "";

    [Required]
    [MaxLength(1000)]
    public string PrimarySkills { get; set; } = "";

    [MaxLength(1000)]
    public string? SecondarySkills { get; set; }

    [Required]
    [MaxLength(100)]
    public string HighestEducation { get; set; } = "";

    public int CityId { get; set; }

    [Required(ErrorMessage = "Resume is required.")]
    public IFormFile Resume { get; set; } = null!;

    public string? BotCheck { get; set; }
}
