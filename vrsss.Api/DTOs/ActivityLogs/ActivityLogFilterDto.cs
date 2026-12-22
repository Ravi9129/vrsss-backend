using vrsss.Api.DTOs.Paging;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.ActivityLogs;

public class ActivityLogFilterDto : PageRequestDto
{
    public int? UserId { get; set; }
    public ActivityAction? Action { get; set; }
}
