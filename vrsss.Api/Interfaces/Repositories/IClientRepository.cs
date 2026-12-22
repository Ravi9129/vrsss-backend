using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Clients;
using vrsss.Api.Entities;
using vrsss.Api.Enums;

namespace vrsss.Api.Interfaces.Repositories;

public interface IClientRepository
{
    /// <summary>With their city, by name.</summary>
    Task<PagedResult<Client>> ListAsync(ClientFilterDto filter, CancellationToken ct);

    /// <summary>All clients by name, for dropdowns.</summary>
    Task<List<Client>> ListAllAsync(CancellationToken ct);
    Task<Dictionary<ClientStatus, int>> CountByStatusAsync(CancellationToken ct);

    /// <summary>Open jobs of these clients. A client without one is left out.</summary>
    Task<Dictionary<int, ClientJobCount>> CountOpenJobsAsync(IReadOnlyCollection<int> clientIds, CancellationToken ct);
    Task<Client?> GetActiveAsync(int clientId, CancellationToken ct);
    Task<bool> ExistsActiveAsync(int clientId, CancellationToken ct);
    Task<bool> NameExistsAsync(string name, int? exceptClientId, CancellationToken ct);
    Task AddAsync(Client client, CancellationToken ct);
    Task UpdateAsync(Client client, CancellationToken ct);
}
