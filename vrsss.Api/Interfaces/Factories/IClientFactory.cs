using vrsss.Api.DTOs.Clients;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IClientFactory
{
    Client Create(SaveClientDto dto);
    void Apply(Client client, SaveClientDto dto);
}
