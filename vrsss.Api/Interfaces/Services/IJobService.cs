using vrsss.Api.DTOs.Jobs;

namespace vrsss.Api.Interfaces.Services;

public interface IJobService
{
    Task<List<JobDto>> ListAsync(CancellationToken ct);
    Task CreateAsync(SaveJobDto dto, CancellationToken ct);
    Task UpdateAsync(int jobId, SaveJobDto dto, CancellationToken ct);

    /// <summary>Hides the job; its applications stay.</summary>
    Task DeleteAsync(int jobId, CancellationToken ct);
}
