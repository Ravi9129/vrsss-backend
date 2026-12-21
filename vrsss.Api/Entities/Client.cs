using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

/// <summary>A company that VRSSS hires for.</summary>
public class Client
{
    public int ClientId { get; set; }
    public string Name { get; set; } = "";

    /// <summary>A value of the Industry job master.</summary>
    public string Industry { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public string Website { get; set; } = "";
    public string Address { get; set; } = "";
    public ClientStatus Status { get; set; } = ClientStatus.Prospect;
    public string Notes { get; set; } = "";

    /// <summary>Deleted clients are only hidden, so their jobs keep the company name.</summary>
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
