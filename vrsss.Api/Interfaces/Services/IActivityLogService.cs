using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ActivityLogs;

namespace vrsss.Api.Interfaces.Services;

public interface IActivityLogService
{
    Task<PagedResult<ActivityLogDto>> ListAsync(ActivityLogFilterDto filter, CancellationToken ct);
}
