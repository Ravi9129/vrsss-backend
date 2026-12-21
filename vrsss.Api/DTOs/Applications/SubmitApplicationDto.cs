using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.Applications;

/// <summary>Fields of the Apply Job form on the website.</summary>
public class SubmitApplicationDto
{
    /// <summary>Public job code; empty for a general application.</summary>
    public string? JobId { get; set; }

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
