using Microsoft.EntityFrameworkCore.ChangeTracking;
using vrsss.Api.Entities;
using vrsss.Api.Security;

namespace vrsss.Api.Interfaces.Factories;

public interface IActivityLogFactory
{
    /// <summary>Null when nothing changed, or for records that are not logged, such as sessions.</summary>
    ActivityLog? Create(EntityEntry entry, CurrentUser currentUser);
}
