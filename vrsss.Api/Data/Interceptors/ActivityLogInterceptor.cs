using Microsoft.EntityFrameworkCore.Diagnostics;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Security;

namespace vrsss.Api.Data.Interceptors;

/// <summary>
/// Adds an activity log entry for every record a team member creates, changes or deletes.
/// The entry is saved together with the change, so one never exists without the other.
/// </summary>
public class ActivityLogInterceptor : SaveChangesInterceptor
{
    private readonly CurrentUser _currentUser;
    private readonly IActivityLogFactory _activityLogFactory;

    public ActivityLogInterceptor(CurrentUser currentUser, IActivityLogFactory activityLogFactory)
    {
        _currentUser = currentUser;
        _activityLogFactory = activityLogFactory;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (_currentUser.IsKnown && eventData.Context is { } db)
        {
            var logs = db.ChangeTracker.Entries()
                .Select(entry => _activityLogFactory.Create(entry, _currentUser))
                .OfType<ActivityLog>()
                .ToList();
            db.AddRange(logs);
        }
        return ValueTask.FromResult(result);
    }
}
