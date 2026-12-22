using vrsss.Api.DTOs.Dashboard;

namespace vrsss.Api.Interfaces.Repositories;

/// <summary>The numbers on the overview.</summary>
public interface IDashboardRepository
{
    Task<DashboardCountDto> CountJobsAsync(DateTimeOffset newSince, CancellationToken ct);
    Task<DashboardCountDto> CountApplicationsAsync(DateTimeOffset newSince, CancellationToken ct);
    Task<DashboardCountDto> CountEnquiriesAsync(DateTimeOffset newSince, CancellationToken ct);
    Task<DashboardCountDto> CountClientsAsync(CancellationToken ct);
    Task<DashboardCountDto> CountTeamAsync(CancellationToken ct);
}
