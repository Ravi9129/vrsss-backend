using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IJobRepository
{
    /// <summary>Jobs that are not deleted, with city, client and recruiter, newest first.</summary>
    Task<PagedResult<Job>> ListAsync(JobFilterDto filter, CancellationToken ct);

    /// <summary>Jobs that visitors can apply for today, newest first.</summary>
    Task<PagedResult<Job>> ListOpenAsync(PublicJobFilterDto filter, DateOnly today, CancellationToken ct);

    /// <summary>The different values that the open jobs have.</summary>
    Task<PublicJobOptionsDto> GetOpenOptionsAsync(DateOnly today, CancellationToken ct);

    /// <summary>All jobs that are not deleted, for dropdowns.</summary>
    Task<List<Job>> ListAllAsync(CancellationToken ct);

    /// <summary>Jobs of this recruiter that are not closed.</summary>
    Task<List<Job>> ListForRecruiterAsync(int userId, CancellationToken ct);

    /// <summary>With city, client and recruiter.</summary>
    Task<Job?> GetActiveAsync(int jobId, CancellationToken ct);

    Task AddAsync(Job job, CancellationToken ct);
    Task UpdateAsync(Job job, CancellationToken ct);
}
