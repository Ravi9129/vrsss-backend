using vrsss.Api.DTOs.Clients;

namespace vrsss.Api.Interfaces.Services;

public interface IClientService
{
    Task<List<ClientDto>> ListAsync(CancellationToken ct);
    Task CreateAsync(SaveClientDto dto, CancellationToken ct);
    Task UpdateAsync(int clientId, SaveClientDto dto, CancellationToken ct);

    /// <summary>Hides the client; its jobs keep the company name.</summary>
    Task DeleteAsync(int clientId, CancellationToken ct);
}
