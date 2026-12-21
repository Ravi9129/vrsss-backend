using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class JobRepository : Repository<Job>, IJobRepository
{
    public JobRepository(AppDbContext db)
        : base(db)
    {
    }

    public Task<List<Job>> ListActiveAsync(CancellationToken ct) =>
        Set.AsNoTracking()
            .Include(job => job.City)
            .Where(job => job.IsActive)
            .OrderByDescending(job => job.CreatedAt)
            .ToListAsync(ct);

    public Task<Job?> GetActiveAsync(int id, CancellationToken ct) =>
        Set.FirstOrDefaultAsync(job => job.Id == id && job.IsActive, ct);
}
