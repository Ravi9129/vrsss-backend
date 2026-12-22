using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ActivityLogs;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class ActivityLogService : IActivityLogService
{
    private readonly IActivityLogRepository _activityLogRepository;

    public ActivityLogService(IActivityLogRepository activityLogRepository)
    {
        _activityLogRepository = activityLogRepository;
    }

    public async Task<PagedResult<ActivityLogDto>> ListAsync(ActivityLogFilterDto filter, CancellationToken ct) =>
        (await _activityLogRepository.ListAsync(filter, ct)).Convert(log => log.ToDto());
}
