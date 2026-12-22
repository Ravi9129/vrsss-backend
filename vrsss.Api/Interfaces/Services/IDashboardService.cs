using vrsss.Api.DTOs.Dashboard;

namespace vrsss.Api.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(int userId, CancellationToken ct);
}
