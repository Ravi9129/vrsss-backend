using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Repositories;

public interface ICityRepository : IRepository<City>
{
    Task<List<City>> ListAsync(CancellationToken ct);

    /// <summary>Ignores upper and lower case.</summary>
    Task<City?> GetByNameAsync(string name, CancellationToken ct);
}
