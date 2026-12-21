using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Clients;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;
    private readonly ICityRepository _cityRepository;
    private readonly IClientFactory _clientFactory;

    public ClientService(IClientRepository clientRepository, ICityRepository cityRepository, IClientFactory clientFactory)
    {
        _clientRepository = clientRepository;
        _cityRepository = cityRepository;
        _clientFactory = clientFactory;
    }

    public async Task<List<ClientDto>> ListAsync(CancellationToken ct) =>
        (await _clientRepository.ListActiveAsync(ct)).ConvertAll(client => client.ToDto());

    public async Task CreateAsync(SaveClientDto dto, CancellationToken ct)
    {
        await CheckAsync(dto, null, ct);
        await _clientRepository.AddAsync(_clientFactory.Create(dto), ct);
    }

    public async Task UpdateAsync(int clientId, SaveClientDto dto, CancellationToken ct)
    {
        var client = await GetAsync(clientId, ct);
        await CheckAsync(dto, clientId, ct);
        _clientFactory.Apply(client, dto);
        await _clientRepository.UpdateAsync(client, ct);
    }

    public async Task DeleteAsync(int clientId, CancellationToken ct)
    {
        var client = await GetAsync(clientId, ct);
        client.IsActive = false;
        await _clientRepository.UpdateAsync(client, ct);
    }

    private async Task<Client> GetAsync(int clientId, CancellationToken ct) =>
        await _clientRepository.GetActiveAsync(clientId, ct) ?? throw AppException.NotFound("This client no longer exists.");

    private async Task CheckAsync(SaveClientDto dto, int? clientId, CancellationToken ct)
    {
        if (!await _cityRepository.ExistsAsync(dto.CityId, ct))
        {
            throw AppException.BadRequest("Select a city from the list.");
        }
        if (await _clientRepository.NameExistsAsync(dto.ClientName, clientId, ct))
        {
            throw AppException.Conflict("A client with this name already exists.");
        }
    }
}
