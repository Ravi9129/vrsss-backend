using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Data;
using vrsss.Api.DTOs.Clients;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _db;

    public ClientRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<Client>> ListAsync(ClientFilterDto filter, CancellationToken ct)
    {
        var query = _db.Clients.AsNoTracking().Include(client => client.City).Where(client => client.IsActive);
        if (filter.Status is { } status)
        {
            query = query.Where(client => client.Status == status);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = SearchText.ToPattern(filter.Search);
            query = query.Where(client => EF.Functions.ILike(client.Name, pattern)
                || EF.Functions.ILike(client.ContactPerson, pattern)
                || EF.Functions.ILike(client.Industry, pattern)
                || EF.Functions.ILike(client.City.Name, pattern));
        }
        return query.OrderBy(client => client.Name).ThenBy(client => client.ClientId).ToPageAsync(filter, ct);
    }

    public Task<List<Client>> ListAllAsync(CancellationToken ct) =>
        _db.Clients.AsNoTracking().Where(client => client.IsActive).OrderBy(client => client.Name).ToListAsync(ct);

    public Task<Dictionary<ClientStatus, int>> CountByStatusAsync(CancellationToken ct) =>
        _db.Clients.Where(client => client.IsActive)
            .GroupBy(client => client.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(row => row.Status, row => row.Count, ct);

    public async Task<Dictionary<int, ClientJobCount>> CountOpenJobsAsync(IReadOnlyCollection<int> clientIds, CancellationToken ct)
    {
        var rows = await _db.Jobs
            .Where(job => job.IsActive && job.Status == JobStatus.Open && job.ClientId != null && clientIds.Contains(job.ClientId.Value))
            .GroupBy(job => job.ClientId!.Value)
            .Select(group => new { ClientId = group.Key, OpenJobs = group.Count(), Openings = group.Sum(job => job.Openings) })
            .ToListAsync(ct);
        return rows.ToDictionary(row => row.ClientId, row => new ClientJobCount(row.ClientId, row.OpenJobs, row.Openings));
    }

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
