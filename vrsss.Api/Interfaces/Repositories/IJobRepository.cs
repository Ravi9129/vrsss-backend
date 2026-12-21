using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IJobRepository
{
    /// <summary>Open jobs with their city, newest first.</summary>
    Task<List<Job>> ListActiveAsync(CancellationToken ct);
    Task<Job?> GetActiveAsync(int jobId, CancellationToken ct);

    Task AddAsync(Job job, CancellationToken ct);
    Task UpdateAsync(Job job, CancellationToken ct);
}
