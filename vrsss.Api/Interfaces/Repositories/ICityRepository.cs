using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface ICityRepository
{
    Task<List<City>> ListAsync(CancellationToken ct);

    /// <summary>Ignores upper and lower case.</summary>
    Task<City?> GetByNameAsync(string name, CancellationToken ct);

    /// <summary>True when a job, also a deleted one, or an application refers to the city.</summary>
    Task<bool> IsUsedAsync(int cityId, CancellationToken ct);

    Task<City?> GetByIdAsync(int cityId, CancellationToken ct);
    Task<bool> ExistsAsync(int cityId, CancellationToken ct);
    Task AddAsync(City city, CancellationToken ct);
    Task UpdateAsync(City city, CancellationToken ct);
    Task DeleteAsync(City city, CancellationToken ct);
}
