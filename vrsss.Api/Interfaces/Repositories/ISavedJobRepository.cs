using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface ISavedJobRepository
{
    /// <summary>Saved jobs with their city, last saved first. Deleted jobs are left out.</summary>
    Task<List<SavedJob>> ListAsync(int candidateId, CancellationToken ct);
    Task<bool> ExistsAsync(int candidateId, int jobId, CancellationToken ct);
    Task AddAsync(SavedJob savedJob, CancellationToken ct);
    Task DeleteAsync(int candidateId, int jobId, CancellationToken ct);
}
