using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class CityRepository : ICityRepository
{
    private readonly AppDbContext _db;

    public CityRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<City>> ListAsync(CancellationToken ct) =>
        _db.Cities.AsNoTracking().OrderBy(city => city.Name).ToListAsync(ct);

    public Task<City?> GetByNameAsync(string name, CancellationToken ct) =>
        _db.Cities.AsNoTracking().FirstOrDefaultAsync(city => city.Name.ToLower() == name.ToLower(), ct);

    public async Task<bool> IsUsedAsync(int cityId, CancellationToken ct) =>
        await _db.Jobs.AnyAsync(job => job.CityId == cityId, ct)
        || await _db.JobApplications.AnyAsync(application => application.CityId == cityId, ct)
        || await _db.Clients.AnyAsync(client => client.CityId == cityId, ct)
        || await _db.Candidates.AnyAsync(candidate => candidate.CityId == cityId, ct);

    public Task<City?> GetByIdAsync(int cityId, CancellationToken ct) =>
        _db.Cities.FirstOrDefaultAsync(city => city.CityId == cityId, ct);

    public Task<bool> ExistsAsync(int cityId, CancellationToken ct) =>
        _db.Cities.AnyAsync(city => city.CityId == cityId, ct);

    public Task AddAsync(City city, CancellationToken ct)
    {
        _db.Cities.Add(city);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(City city, CancellationToken ct)
    {
        // Loaded with this context, only the changed columns are saved, so two people never undo each other's changes.
        if (_db.Entry(city).State == EntityState.Detached)
        {
            _db.Cities.Update(city);
        }
        return _db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(City city, CancellationToken ct)
    {
        _db.Cities.Remove(city);
        return _db.SaveChangesAsync(ct);
    }
}
