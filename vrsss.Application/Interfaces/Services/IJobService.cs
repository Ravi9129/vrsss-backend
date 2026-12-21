using vrsss.Application.DTOs.Jobs;

namespace vrsss.Application.Interfaces.Services;

public interface IJobService
{
    Task<List<JobDto>> ListAsync(CancellationToken ct);
    Task CreateAsync(SaveJobDto dto, CancellationToken ct);
    Task UpdateAsync(int id, SaveJobDto dto, CancellationToken ct);

    /// <summary>Hides the job; its applications stay.</summary>
    Task DeleteAsync(int id, CancellationToken ct);
}
