using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Services;

public interface IJobAlertService
{
    /// <summary>Emails the candidates whose skills match a job, once, when it is open for the first time.</summary>
    Task SendAsync(Job job, CancellationToken ct);
}
