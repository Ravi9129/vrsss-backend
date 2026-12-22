namespace vrsss.Api.DTOs.Meetings;

/// <summary>A server that helps two browsers find each other. Comes from "Meeting:IceServers" in the settings.</summary>
public class IceServerDto
{
    public List<string> Urls { get; set; } = [];
    public string? Username { get; set; }
    public string? Credential { get; set; }
}
