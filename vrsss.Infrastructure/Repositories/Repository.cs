using Microsoft.EntityFrameworkCore;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Domain.Common;
using vrsss.Infrastructure.Persistence;

namespace vrsss.Infrastructure.Repositories;

public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly AppDbContext _db;

    protected Repository(AppDbContext db)
    {
        _db = db;
        Set = db.Set<TEntity>();
    }

    protected DbSet<TEntity> Set { get; }

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct) =>
        Set.FirstOrDefaultAsync(entity => entity.Id == id, ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct) => Set.AnyAsync(entity => entity.Id == id, ct);

    public Task AddAsync(TEntity entity, CancellationToken ct)
    {
        Set.Add(entity);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(TEntity entity, CancellationToken ct)
    {
        Set.Update(entity);
        return _db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(TEntity entity, CancellationToken ct)
    {
        Set.Remove(entity);
        return _db.SaveChangesAsync(ct);
    }
}
