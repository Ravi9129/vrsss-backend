using System.ComponentModel.DataAnnotations;

namespace vrsss.Application.DTOs.Jobs;

public class SaveJobDto
{
    [Required]
    [MaxLength(200)]
    public string JobTitle { get; set; } = "";

    public int CityId { get; set; }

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
