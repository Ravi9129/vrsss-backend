using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.ActivityLogs;

public class ActivityLogDto
{
    public int ActivityLogId { get; set; }
    public string UserName { get; set; } = "";
    public ActivityAction Action { get; set; }
    public string Subject { get; set; } = "";
    public string Title { get; set; } = "";
    public string Details { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
}
