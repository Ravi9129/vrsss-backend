using vrsss.Domain.Common;

namespace vrsss.Application.Interfaces.Repositories;

/// <summary>Operations every repository shares. Changes are stored by <see cref="IUnitOfWork"/>.</summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    void Add(TEntity entity);
    void Remove(TEntity entity);
}
