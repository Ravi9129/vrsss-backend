using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Services;

/// <summary>Tells the candidate and the team about an interview, by email and on open pages.</summary>
public interface IInterviewNotifier
{
    /// <param name="isChange">False for a new interview, true when an earlier one got new details.</param>
    Task ScheduledAsync(Interview interview, JobApplication application, bool isChange, CancellationToken ct);
    Task CancelledAsync(Interview interview, JobApplication application, CancellationToken ct);

    /// <summary>A change that the candidate needs no email about, such as feedback.</summary>
    Task ChangedAsync(JobApplication application);
    Task AnsweredAsync(Interview interview, CancellationToken ct);
}
