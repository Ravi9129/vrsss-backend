using vrsss.Api.Common.Models;

namespace vrsss.Api.Interfaces.Repositories;

public interface IReportRepository
{
    /// <summary>The applications received in this time, with only the columns the reports count.</summary>
    Task<List<ApplicationReportRow>> ListApplicationsAsync(DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct);
}
