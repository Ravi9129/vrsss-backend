using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ActivityLogs;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

/// <summary>Reads the log. Entries are written by ActivityLogInterceptor together with the change itself.</summary>
public interface IActivityLogRepository
{
    Task<PagedResult<ActivityLog>> ListAsync(ActivityLogFilterDto filter, CancellationToken ct);
}
