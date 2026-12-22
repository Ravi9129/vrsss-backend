using vrsss.Api.DTOs.ActivityLogs;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class ActivityLogMappings
{
    public static ActivityLogDto ToDto(this ActivityLog log) => new()
    {
        ActivityLogId = log.ActivityLogId,
        UserName = log.UserName,
        Action = log.Action,
        Subject = log.Subject,
        Title = log.Title,
        Details = log.Details,
        CreatedAt = log.CreatedAt
    };
}
