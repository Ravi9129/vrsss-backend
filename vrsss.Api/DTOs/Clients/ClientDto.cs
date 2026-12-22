using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Clients;

public class ClientDto
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = "";
    public string Industry { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public int CityId { get; set; }
    public string CityName { get; set; } = "";
    public string Website { get; set; } = "";
    public string Address { get; set; } = "";
    public ClientStatus Status { get; set; }
    public string Notes { get; set; } = "";
    public int OpenJobs { get; set; }
    public int Openings { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
