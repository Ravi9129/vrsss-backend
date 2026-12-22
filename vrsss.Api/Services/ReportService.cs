using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Reports;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;
    private readonly IJobMasterRepository _jobMasterRepository;

    public ReportService(IReportRepository reportRepository, IJobMasterRepository jobMasterRepository)
    {
        _reportRepository = reportRepository;
        _jobMasterRepository = jobMasterRepository;
    }

    public async Task<ReportDto> GetAsync(ReportFilterDto filter, CancellationToken ct)
    {
        if (filter.From > filter.To)
        {
            throw AppException.BadRequest("The first day must be before the last day.");
        }
        DateTimeOffset? from = filter.From is { } first ? IndiaTime.StartOf(first) : null;
        DateTimeOffset? to = filter.To is { } last ? IndiaTime.StartOf(last.AddDays(1)) : null;
        var rows = await _reportRepository.ListApplicationsAsync(from, to, ct);
        var statuses = await _jobMasterRepository.ListAsync([JobMasterKind.ApplicationStatus], ct);
        var hiredNames = NamesOf(statuses, ApplicationOutcome.Hired);
        var rejectedNames = NamesOf(statuses, ApplicationOutcome.Rejected);
        bool IsHired(ApplicationReportRow row) => !row.IsWithdrawn && hiredNames.Contains(row.StatusName);

        return new ReportDto
        {
            StatusNames = statuses.ConvertAll(status => status.Name),
            Applications = rows.Count,
            Hired = rows.Count(IsHired),
            Rejected = rows.Count(row => !row.IsWithdrawn && rejectedNames.Contains(row.StatusName)),
            Withdrawn = rows.Count(row => row.IsWithdrawn),
            AverageDaysToHire = AverageDays(rows.Where(IsHired)),
            Jobs = rows.GroupBy(row => row.JobId).Select(group => CreateJob([.. group], IsHired))
                .OrderByDescending(job => job.Applications).ThenBy(job => job.JobTitle).ToList(),
            Clients = rows.Where(row => row.JobId is not null).GroupBy(row => row.ClientName)
                .Select(group => new ClientReportDto
                {
                    ClientName = group.Key.Length > 0 ? group.Key : "VRSSS (internal)",
                    Jobs = group.Select(row => row.JobId).Distinct().Count(),
                    Applications = group.Count(),
                    Hired = group.Count(IsHired)
                })
                .OrderByDescending(client => client.Hired).ThenByDescending(client => client.Applications).ToList()
        };
    }

    private static JobReportDto CreateJob(List<ApplicationReportRow> rows, Func<ApplicationReportRow, bool> isHired) => new()
    {
        JobId = rows[0].JobId,
        JobTitle = rows[0].JobTitle,
        ClientName = rows[0].ClientName,
        Openings = rows[0].Openings,
        Applications = rows.Count,
        Hired = rows.Count(isHired),
        Withdrawn = rows.Count(row => row.IsWithdrawn),
        AverageDaysToHire = AverageDays(rows.Where(isHired)),
        StatusCounts = rows.Where(row => !row.IsWithdrawn).GroupBy(row => row.StatusName)
            .ToDictionary(group => group.Key, group => group.Count())
    };

    private static double? AverageDays(IEnumerable<ApplicationReportRow> hires)
    {
        var days = hires.Select(row => ((row.StatusUpdatedAt ?? row.CreatedAt) - row.CreatedAt).TotalDays).ToList();
        return days.Count > 0 ? Math.Round(days.Average(), 1) : null;
    }

    private static HashSet<string> NamesOf(List<JobMaster> statuses, ApplicationOutcome outcome) =>
        statuses.Where(status => status.Outcome == outcome).Select(status => status.Name).ToHashSet();
}
