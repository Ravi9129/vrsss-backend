using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Repositories;

public interface IJobRepository : IRepository<Job>
{
    /// <summary>Open jobs with their city, newest first.</summary>
    Task<List<Job>> ListActiveAsync(CancellationToken ct);
    Task<Job?> GetActiveAsync(int id, CancellationToken ct);
}
