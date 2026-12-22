using vrsss.Api.DTOs.Candidates;

namespace vrsss.Api.Interfaces.Services;

public interface ISavedJobService
{
    Task<List<SavedJobDto>> ListAsync(int candidateId, CancellationToken ct);
    Task SaveAsync(int candidateId, int jobId, CancellationToken ct);
    Task RemoveAsync(int candidateId, int jobId, CancellationToken ct);
}
