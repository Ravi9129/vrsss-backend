using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Clients;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class ClientMappings
{
    public static ClientDto ToDto(this Client client, ClientJobCount? jobs = null) => new()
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
        OpenJobs = jobs?.OpenJobs ?? 0,
        Openings = jobs?.Openings ?? 0,
        CreatedAt = client.CreatedAt
    };

    public static ClientOptionDto ToOptionDto(this Client client) => new() { ClientId = client.ClientId, ClientName = client.Name };
}
