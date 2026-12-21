using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class ApplicationRepository : Repository<JobApplication>, IApplicationRepository
{
    public ApplicationRepository(AppDbContext db)
        : base(db)
    {
    }

    public Task<List<JobApplication>> ListAsync(CancellationToken ct) =>
        Set.AsNoTracking()
            .Include(item => item.Job)
            .Include(item => item.City)
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync(ct);

    public Task<JobApplication?> GetWithResumeAsync(int id, CancellationToken ct) =>
        Set.AsNoTracking().Include(item => item.Resume).FirstOrDefaultAsync(item => item.Id == id, ct);
}
