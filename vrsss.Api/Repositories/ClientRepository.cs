using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _db;

    public ClientRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Client>> ListActiveAsync(CancellationToken ct) =>
        _db.Clients.AsNoTracking()
            .Include(client => client.City)
            .Where(client => client.IsActive)
            .OrderBy(client => client.Name)
            .ToListAsync(ct);

    public Task<Client?> GetActiveAsync(int clientId, CancellationToken ct) =>
        _db.Clients.FirstOrDefaultAsync(client => client.ClientId == clientId && client.IsActive, ct);

    public Task<bool> ExistsActiveAsync(int clientId, CancellationToken ct) =>
        _db.Clients.AnyAsync(client => client.ClientId == clientId && client.IsActive, ct);

    public Task<bool> NameExistsAsync(string name, int? exceptClientId, CancellationToken ct)
    {
        var lowerName = name.Trim().ToLower();
        return _db.Clients.AnyAsync(
            client => client.IsActive && client.Name.ToLower() == lowerName && client.ClientId != exceptClientId, ct);
    }

    public Task AddAsync(Client client, CancellationToken ct)
    {
        _db.Clients.Add(client);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Client client, CancellationToken ct)
    {
        if (_db.Entry(client).State == EntityState.Detached)
        {
            _db.Clients.Update(client);
        }
        return _db.SaveChangesAsync(ct);
    }
}
