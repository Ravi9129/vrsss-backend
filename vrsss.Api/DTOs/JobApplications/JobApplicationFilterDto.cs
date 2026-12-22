using System.ComponentModel.DataAnnotations;
using vrsss.Api.DTOs.Paging;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.JobApplications;

public class JobApplicationFilterDto : PageRequestDto
{
    public int? JobId { get; set; }

    [MaxLength(100)]
    public string? StatusName { get; set; }
    public int? RecruiterId { get; set; }

    /// <summary>Leaves out applications that the candidate took back.</summary>
    public bool HideWithdrawn { get; set; }
    public ApplicationSort Sort { get; set; }
}
