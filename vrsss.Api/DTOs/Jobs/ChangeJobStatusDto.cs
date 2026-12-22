using System.ComponentModel.DataAnnotations;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Jobs;

public class ChangeJobStatusDto
{
    [Required(ErrorMessage = "Select a status.")]
    [EnumDataType(typeof(JobStatus), ErrorMessage = "Select a status.")]
    public JobStatus? Status { get; set; }
}
