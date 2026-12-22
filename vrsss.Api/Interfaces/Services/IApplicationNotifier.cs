using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Services;

/// <summary>Tells the candidate and the team about an application, by email and on open pages.</summary>
public interface IApplicationNotifier
{
    Task ReceivedAsync(JobApplication application, string jobTitle, CancellationToken ct);
    Task StatusChangedAsync(JobApplication application, CancellationToken ct);
    Task WithdrawnAsync(JobApplication application, CancellationToken ct);
}
