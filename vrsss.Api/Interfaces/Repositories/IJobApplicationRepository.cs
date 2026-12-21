using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IJobApplicationRepository
{
    /// <summary>Applications with their job and city, newest first.</summary>
    Task<List<JobApplication>> ListAsync(CancellationToken ct);

    /// <summary>One application with its resume file.</summary>
    Task<JobApplication?> GetWithResumeAsync(int jobApplicationId, CancellationToken ct);

    /// <summary>One application without its resume, tracked so that a change can be saved.</summary>
    Task<JobApplication?> GetByIdAsync(int jobApplicationId, CancellationToken ct);

    /// <summary>Applications of one candidate with their job, city and status history, newest first.</summary>
    Task<List<JobApplication>> ListForCandidateAsync(int candidateId, CancellationToken ct);

    Task AddAsync(JobApplication application, CancellationToken ct);
    Task UpdateAsync(JobApplication application, CancellationToken ct);
}
