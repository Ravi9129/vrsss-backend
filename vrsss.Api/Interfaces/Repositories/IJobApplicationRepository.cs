using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IJobApplicationRepository
{
    /// <summary>With job, city and recruiter.</summary>
    Task<PagedResult<JobApplication>> ListAsync(JobApplicationFilterDto filter, CancellationToken ct);

    /// <summary>Running applications whose recruiter, or the recruiter of their job, is this user. Oldest first.</summary>
    Task<List<JobApplication>> ListForRecruiterAsync(int userId, IReadOnlyCollection<string> finalStatusNames, CancellationToken ct);
    Task<JobApplication?> GetWithResumeAsync(int jobApplicationId, CancellationToken ct);

    /// <summary>With its job.</summary>
    Task<JobApplication?> GetByIdAsync(int jobApplicationId, CancellationToken ct);

    /// <summary>Applications of one candidate with their history, newest first.</summary>
    Task<List<JobApplication>> ListForCandidateAsync(int candidateId, CancellationToken ct);

    /// <summary>True when a running application with this email or of this candidate exists; one that was taken back does not count.</summary>
    Task<bool> ExistsForJobAsync(int jobId, string email, int? candidateId, CancellationToken ct);
    Task<bool> ExistsAsync(int jobApplicationId, CancellationToken ct);
    Task<bool> StatusIsUsedAsync(string statusName, CancellationToken ct);
    Task<List<ApplicationStatusChange>> ListStatusChangesAsync(int jobApplicationId, CancellationToken ct);

    /// <summary>Applicants and hires of these jobs. A job without applicants is left out.</summary>
    Task<Dictionary<int, JobProgress>> CountByJobAsync(
        IReadOnlyCollection<int> jobIds, IReadOnlyCollection<string> hiredStatusNames, CancellationToken ct);

    /// <summary>Average scorecard rating of these applications. One without a scorecard is left out.</summary>
    Task<Dictionary<int, double>> AverageRatingsAsync(IReadOnlyCollection<int> jobApplicationIds, CancellationToken ct);
    Task AddAsync(JobApplication application, CancellationToken ct);
    Task UpdateAsync(JobApplication application, CancellationToken ct);

    /// <summary>Marks the application as taken back and ends its coming interviews and open offer in the same step.</summary>
    Task WithdrawAsync(JobApplication application, DateTimeOffset now, CancellationToken ct);
}
