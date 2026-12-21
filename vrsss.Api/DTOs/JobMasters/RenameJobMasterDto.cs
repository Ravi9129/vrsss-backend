using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.JobMasters;

public class RenameJobMasterDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";
}
