using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.JobApplications;

public class ChangeApplicationStatusDto
{
    /// <summary>A value of the ApplicationStatus job master.</summary>
    [Required(ErrorMessage = "Select a status.")]
    [MaxLength(100)]
    public string StatusName { get; set; } = "";
}
