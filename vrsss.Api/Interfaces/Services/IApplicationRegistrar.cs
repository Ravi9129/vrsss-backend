using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Services;

/// <summary>The last step of every way to apply: one application per person and job, the first status and the emails.</summary>
public interface IApplicationRegistrar
{
    /// <summary>Fails when the job does not take applications any more.</summary>
    Task<Job> GetOpenJobAsync(int jobId, CancellationToken ct);

    /// <param name="job">Null for a general application.</param>
    Task RegisterAsync(JobApplication application, Job? job, CancellationToken ct);
}
