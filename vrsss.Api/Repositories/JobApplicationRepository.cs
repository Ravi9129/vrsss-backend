using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class JobApplicationRepository : IJobApplicationRepository
{
    private readonly AppDbContext _db;

    public JobApplicationRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<JobApplication>> ListAsync(CancellationToken ct) =>
        _db.JobApplications.AsNoTracking()
            .Include(item => item.Job)
            .Include(item => item.City)
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync(ct);

    public Task<JobApplication?> GetWithResumeAsync(int jobApplicationId, CancellationToken ct) =>
        _db.JobApplications.AsNoTracking().Include(item => item.Resume)
            .FirstOrDefaultAsync(item => item.JobApplicationId == jobApplicationId, ct);

    public Task<JobApplication?> GetByIdAsync(int jobApplicationId, CancellationToken ct) =>
        _db.JobApplications.FirstOrDefaultAsync(item => item.JobApplicationId == jobApplicationId, ct);

    public Task<List<JobApplication>> ListForCandidateAsync(int candidateId, CancellationToken ct) =>
        _db.JobApplications.AsNoTracking()
            .Include(item => item.Job)
            .Include(item => item.City)
            .Include(item => item.StatusChanges.OrderBy(change => change.ChangedAt))
            .Where(item => item.CandidateId == candidateId)
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync(ct);

    public Task AddAsync(JobApplication application, CancellationToken ct)
    {
        _db.JobApplications.Add(application);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(JobApplication application, CancellationToken ct)
    {
        if (_db.Entry(application).State == EntityState.Detached)
        {
            _db.JobApplications.Update(application);
        }
        return _db.SaveChangesAsync(ct);
    }
}
