using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _db;

    public JobRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Job>> ListActiveAsync(CancellationToken ct) =>
        _db.Jobs.AsNoTracking()
            .Include(job => job.City)
            .Include(job => job.Client)
            .Where(job => job.IsActive)
            .OrderByDescending(job => job.CreatedAt)
            .ToListAsync(ct);

    public Task<Job?> GetActiveAsync(int jobId, CancellationToken ct) =>
        _db.Jobs.FirstOrDefaultAsync(job => job.JobId == jobId && job.IsActive, ct);

    public Task AddAsync(Job job, CancellationToken ct)
    {
        _db.Jobs.Add(job);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Job job, CancellationToken ct)
    {
        // Loaded with this context, only the changed columns are saved, so two people never undo each other's changes.
        if (_db.Entry(job).State == EntityState.Detached)
        {
            _db.Jobs.Update(job);
        }
        return _db.SaveChangesAsync(ct);
    }
}
