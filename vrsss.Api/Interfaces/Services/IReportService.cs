using vrsss.Api.DTOs.Reports;

namespace vrsss.Api.Interfaces.Services;

public interface IReportService
{
    Task<ReportDto> GetAsync(ReportFilterDto filter, CancellationToken ct);
}
