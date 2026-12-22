using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class JobMasterRepository : IJobMasterRepository
{
    private readonly AppDbContext _db;

    public JobMasterRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<JobMaster>> ListAsync(CancellationToken ct) =>
        _db.JobMasters.AsNoTracking().OrderBy(item => item.JobMasterId).ToListAsync(ct);

    public Task<List<JobMaster>> ListAsync(IReadOnlyCollection<JobMasterKind> kinds, CancellationToken ct) =>
        _db.JobMasters.AsNoTracking().Where(item => kinds.Contains(item.Kind)).OrderBy(item => item.JobMasterId).ToListAsync(ct);

    public Task<JobMaster?> GetByNameAsync(JobMasterKind kind, string name, CancellationToken ct) =>
        _db.JobMasters.AsNoTracking().FirstOrDefaultAsync(item => item.Kind == kind && item.Name.ToLower() == name.ToLower(), ct);

    public Task<JobMaster?> GetByIdAsync(int jobMasterId, CancellationToken ct) =>
        _db.JobMasters.FirstOrDefaultAsync(item => item.JobMasterId == jobMasterId, ct);

    public Task AddAsync(JobMaster item, CancellationToken ct)
    {
        _db.JobMasters.Add(item);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(JobMaster item, CancellationToken ct)
    {
        // Loaded with this context, only the changed columns are saved, so two people never undo each other's changes.
        if (_db.Entry(item).State == EntityState.Detached)
        {
            _db.JobMasters.Update(item);
        }
        return _db.SaveChangesAsync(ct);
    }

    public async Task RenameApplicationStatusAsync(JobMaster item, string oldName, CancellationToken ct)
    {
        // Both or neither: an application with an unknown status would fall out of the pipeline.
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        await UpdateAsync(item, ct);
        await _db.JobApplications.Where(application => application.StatusName == oldName)
            .ExecuteUpdateAsync(update => update.SetProperty(application => application.StatusName, item.Name), ct);
        await transaction.CommitAsync(ct);
    }

    public Task DeleteAsync(JobMaster item, CancellationToken ct)
    {
        _db.JobMasters.Remove(item);
        return _db.SaveChangesAsync(ct);
    }
}
