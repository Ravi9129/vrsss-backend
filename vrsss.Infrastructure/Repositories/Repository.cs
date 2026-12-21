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

    public void Add(TEntity entity) => Set.Add(entity);

    public void Remove(TEntity entity) => Set.Remove(entity);
}
