using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Services;

public interface IJobService
{
    /// <summary>For the team, with the client, applicants and hires.</summary>
    Task<PagedResult<JobDto>> ListAsync(JobFilterDto filter, CancellationToken ct);
    Task<JobDto> GetAsync(int jobId, CancellationToken ct);

    /// <summary>All jobs for dropdowns.</summary>
    Task<List<JobOptionDto>> ListOptionsAsync(CancellationToken ct);

    /// <summary>For visitors: only jobs that can be applied for, without the client.</summary>
    Task<PagedResult<PublicJobDto>> ListPublicAsync(PublicJobFilterDto filter, CancellationToken ct);
    Task<PublicJobDto> GetPublicAsync(int jobId, CancellationToken ct);
    Task<PublicJobOptionsDto> GetPublicOptionsAsync(CancellationToken ct);

    /// <summary>The jobs with their applicants and hires counted.</summary>
    Task<List<JobDto>> CountProgressAsync(List<Job> jobs, CancellationToken ct);
    Task CreateAsync(SaveJobDto dto, CancellationToken ct);
    Task UpdateAsync(int jobId, SaveJobDto dto, CancellationToken ct);
    Task ChangeStatusAsync(int jobId, ChangeJobStatusDto dto, CancellationToken ct);
    Task DeleteAsync(int jobId, CancellationToken ct);
}
