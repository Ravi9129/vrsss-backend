using System.ComponentModel.DataAnnotations;
using vrsss.Api.Common.Validation;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Jobs;

public class SaveJobDto
{
    [Required]
    [MaxLength(200)]
    public string JobTitle { get; set; } = "";

    public int CityId { get; set; }

    /// <summary>Empty for an internal VRSSS opening.</summary>
    public int? ClientId { get; set; }

    [Range(1, 999, ErrorMessage = "Openings must be between 1 and 999.")]
    public int Openings { get; set; } = 1;

    [EnumDataType(typeof(JobStatus), ErrorMessage = "Select a status.")]
    public JobStatus Status { get; set; }

    /// <summary>Last day to apply; empty for no limit.</summary>
    [UsualDate]
    public DateOnly? LastDate { get; set; }
    public int? RecruiterId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Department { get; set; } = "";

    [Required]
    [MaxLength(50)]
    public string EmploymentType { get; set; } = "";

    [Required]
    public string JobDescription { get; set; } = "";

    [Required]
    public string Requirements { get; set; } = "";

    [MaxLength(1000)]
    public string? Skills { get; set; }

    [MaxLength(50)]
    public string? WorkMode { get; set; }

    [MaxLength(50)]
    public string? Experience { get; set; }

    [MaxLength(100)]
    public string? Salary { get; set; }
}
