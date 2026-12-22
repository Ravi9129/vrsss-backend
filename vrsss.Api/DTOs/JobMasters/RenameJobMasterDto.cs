using System.ComponentModel.DataAnnotations;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.JobMasters;

public class RenameJobMasterDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    /// <summary>Only for an application status. Empty keeps the current meaning.</summary>
    [EnumDataType(typeof(ApplicationOutcome), ErrorMessage = "Select what the status means.")]
    public ApplicationOutcome? Outcome { get; set; }
}
