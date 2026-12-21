using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IClientRepository
{
    /// <summary>Clients that are not deleted, with their city, by name.</summary>
    Task<List<Client>> ListActiveAsync(CancellationToken ct);
    Task<Client?> GetActiveAsync(int clientId, CancellationToken ct);
    Task<bool> ExistsActiveAsync(int clientId, CancellationToken ct);

    /// <summary>Ignores upper and lower case; deleted clients do not count.</summary>
    Task<bool> NameExistsAsync(string name, int? exceptClientId, CancellationToken ct);

    Task AddAsync(Client client, CancellationToken ct);
    Task UpdateAsync(Client client, CancellationToken ct);
}
