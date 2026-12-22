using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

/// <summary>What a team member created, changed or deleted.</summary>
public class ActivityLog
{
    public const int MaxDetailsLength = 2000;

    public int ActivityLogId { get; set; }
    public int UserId { get; set; }

    /// <summary>Copied, so the entry keeps its name when the team member leaves.</summary>
    public string UserName { get; set; } = "";
    public ActivityAction Action { get; set; }

    /// <summary>The kind of record, such as "Job".</summary>
    public string Subject { get; set; } = "";
    public string Title { get; set; } = "";
    public string Details { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
