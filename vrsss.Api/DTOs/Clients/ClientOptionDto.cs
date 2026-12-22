namespace vrsss.Api.DTOs.Clients;

/// <summary>A client in the dropdown of the job form, without its contact details.</summary>
public class ClientOptionDto
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = "";
}
