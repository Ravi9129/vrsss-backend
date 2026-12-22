using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Data;
using vrsss.Api.DTOs.ActivityLogs;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class ActivityLogRepository : IActivityLogRepository
{
    private readonly AppDbContext _db;

    public ActivityLogRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<ActivityLog>> ListAsync(ActivityLogFilterDto filter, CancellationToken ct)
    {
        var query = _db.ActivityLogs.AsNoTracking();
        if (filter.UserId is { } userId)
        {
            query = query.Where(log => log.UserId == userId);
        }
        if (filter.Action is { } action)
        {
            query = query.Where(log => log.Action == action);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = SearchText.ToPattern(filter.Search);
            query = query.Where(log => EF.Functions.ILike(log.Title, pattern)
                || EF.Functions.ILike(log.Subject, pattern)
                || EF.Functions.ILike(log.Details, pattern));
        }
        return query.OrderByDescending(log => log.ActivityLogId).ToPageAsync(filter, ct);
    }
}
