using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class SavedJobRepository : ISavedJobRepository
{
    private readonly AppDbContext _db;

    public SavedJobRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<SavedJob>> ListAsync(int candidateId, CancellationToken ct) =>
        _db.SavedJobs.AsNoTracking()
            .Include(saved => saved.Job).ThenInclude(job => job.City)
            .Where(saved => saved.CandidateId == candidateId && saved.Job.IsActive)
            .OrderByDescending(saved => saved.CreatedAt)
            .ToListAsync(ct);

    public Task<bool> ExistsAsync(int candidateId, int jobId, CancellationToken ct) =>
        _db.SavedJobs.AnyAsync(saved => saved.CandidateId == candidateId && saved.JobId == jobId, ct);

    public Task AddAsync(SavedJob savedJob, CancellationToken ct)
    {
        _db.SavedJobs.Add(savedJob);
        return _db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(int candidateId, int jobId, CancellationToken ct) =>
        _db.SavedJobs.Where(saved => saved.CandidateId == candidateId && saved.JobId == jobId).ExecuteDeleteAsync(ct);
}
