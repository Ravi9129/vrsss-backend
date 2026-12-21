using Microsoft.EntityFrameworkCore;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Domain.Common;
using vrsss.Infrastructure.Persistence;

namespace vrsss.Infrastructure.Repositories;

public abstract class Repository<TEntity>(AppDbContext db) : IRepository<TEntity> where TEntity : BaseEntity
{
    protected DbSet<TEntity> Set { get; } = db.Set<TEntity>();

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct) =>
        Set.FirstOrDefaultAsync(entity => entity.Id == id, ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct) => Set.AnyAsync(entity => entity.Id == id, ct);

    public Task AddAsync(TEntity entity, CancellationToken ct)
    {
        Set.Add(entity);
        return db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(TEntity entity, CancellationToken ct)
    {
        Set.Update(entity);
        return db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(TEntity entity, CancellationToken ct)
    {
        Set.Remove(entity);
        return db.SaveChangesAsync(ct);
    }
}
