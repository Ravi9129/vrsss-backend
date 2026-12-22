namespace vrsss.Api.DTOs.Dashboard;

public class DashboardCountDto
{
    public int Total { get; set; }

    /// <summary>The second number of the tile: new this week, active clients, interviews today or switched-off logins.</summary>
    public int Part { get; set; }
}
