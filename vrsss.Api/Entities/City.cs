namespace vrsss.Api.Entities;

public class City
{
    public int CityId { get; set; }
    public string Name { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
