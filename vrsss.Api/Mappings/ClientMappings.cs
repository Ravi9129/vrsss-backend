using vrsss.Api.DTOs.Clients;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class ClientMappings
{
    public static ClientDto ToDto(this Client client) => new()
    {
        ClientId = client.ClientId,
        ClientName = client.Name,
        Industry = client.Industry,
        ContactPerson = client.ContactPerson,
        Email = client.Email,
        Phone = client.Phone,
        CityId = client.CityId,
        CityName = client.City.Name,
        Website = client.Website,
        Address = client.Address,
        Status = client.Status,
        Notes = client.Notes,
        CreatedAt = client.CreatedAt
    };
}
