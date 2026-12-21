using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Repositories;

public interface IApplicationRepository : IRepository<JobApplication>
{
    /// <summary>Applications with their job and city, newest first.</summary>
    Task<List<JobApplication>> ListAsync(CancellationToken ct);
}
