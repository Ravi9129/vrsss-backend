using vrsss.Api.DTOs.Clients;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class ClientFactory : IClientFactory
{
    public Client Create(SaveClientDto dto)
    {
        var client = new Client();
        Apply(client, dto);
        return client;
    }

    public void Apply(Client client, SaveClientDto dto)
    {
        client.Name = dto.ClientName.Trim();
        client.Industry = dto.Industry.Trim();
        client.ContactPerson = dto.ContactPerson.Trim();
        client.Email = dto.Email.Trim().ToLowerInvariant();
        client.Phone = dto.Phone.Trim();
        client.CityId = dto.CityId;
        client.Website = dto.Website?.Trim() ?? "";
        client.Address = dto.Address?.Trim() ?? "";
        client.Status = dto.Status;
        client.Notes = dto.Notes?.Trim() ?? "";
    }
}
