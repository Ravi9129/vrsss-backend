using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.Candidates;

/// <summary>What a candidate can change on their profile. The email stays, because it is their sign-in.</summary>
public class UpdateCandidateDto
{
    [Required(ErrorMessage = "Enter your full name.")]
    [MaxLength(150)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter your mobile number.")]
    [RegularExpression("^[6-9][0-9]{9}$", ErrorMessage = "Enter a valid 10-digit mobile number.")]
    public string MobileNumber { get; set; } = "";

    [MaxLength(1000)]
    public string? PrimarySkills { get; set; }

    [MaxLength(1000)]
    public string? SecondarySkills { get; set; }

    [MaxLength(100)]
    public string? HighestEducation { get; set; }
    public int? CityId { get; set; }

    [Range(0, 60, ErrorMessage = "Experience must be between 0 and 60 years.")]
    public decimal? ExperienceYears { get; set; }

    [Range(0, 365, ErrorMessage = "Notice period must be between 0 and 365 days.")]
    public int? NoticePeriodDays { get; set; }

    [MaxLength(50)]
    public string? ExpectedCtc { get; set; }
    public bool WantsJobAlerts { get; set; }
}
