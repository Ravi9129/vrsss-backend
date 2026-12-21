using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Repositories;

public interface IApplicationRepository : IRepository<JobApplication>
{
    /// <summary>Applications with their job and city, newest first.</summary>
    Task<List<JobApplication>> ListAsync(CancellationToken ct);

    /// <summary>One application with its resume file.</summary>
    Task<JobApplication?> GetWithResumeAsync(int id, CancellationToken ct);
}
