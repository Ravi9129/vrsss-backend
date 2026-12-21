using Microsoft.EntityFrameworkCore;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Domain.Entities;
using vrsss.Infrastructure.Persistence;

namespace vrsss.Infrastructure.Repositories;

public class CityRepository : Repository<City>, ICityRepository
{
    public CityRepository(AppDbContext db)
        : base(db)
    {
    }

    public Task<List<City>> ListAsync(CancellationToken ct) =>
        Set.AsNoTracking().OrderBy(city => city.Name).ToListAsync(ct);

    public Task<City?> GetByNameAsync(string name, CancellationToken ct) =>
        Set.AsNoTracking().FirstOrDefaultAsync(city => city.Name.ToLower() == name.ToLower(), ct);
}
