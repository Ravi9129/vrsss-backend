using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Clients;
using vrsss.Api.Enums;

namespace vrsss.Api.Interfaces.Services;

public interface IClientService
{
    Task<PagedResult<ClientDto>> ListAsync(ClientFilterDto filter, CancellationToken ct);
    Task<Dictionary<ClientStatus, int>> CountByStatusAsync(CancellationToken ct);
    /// <summary>Names only, for people who post jobs.</summary>
    Task<List<ClientOptionDto>> ListOptionsAsync(CancellationToken ct);
    Task CreateAsync(SaveClientDto dto, CancellationToken ct);
    Task UpdateAsync(int clientId, SaveClientDto dto, CancellationToken ct);

    /// <summary>Hides the client; its jobs keep the company name.</summary>
    Task DeleteAsync(int clientId, CancellationToken ct);
}
