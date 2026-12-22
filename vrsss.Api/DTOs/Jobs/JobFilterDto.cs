using vrsss.Api.DTOs.Paging;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Jobs;

public class JobFilterDto : PageRequestDto
{
    public JobStatus? Status { get; set; }
    public int? ClientId { get; set; }
    public int? RecruiterId { get; set; }
}
