using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Data;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _db;

    public ReportRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<ApplicationReportRow>> ListApplicationsAsync(DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct)
    {
        var query = _db.JobApplications.AsNoTracking();
        if (from is { } start)
        {
            query = query.Where(item => item.CreatedAt >= start);
        }
        if (to is { } end)
        {
            query = query.Where(item => item.CreatedAt < end);
        }
        return query.Select(item => new ApplicationReportRow(
                item.JobId,
                item.Job != null ? item.Job.Title : "General applications",
                item.Job != null && item.Job.Client != null ? item.Job.Client.Name : "",
                item.Job != null ? item.Job.Openings : 0,
                item.StatusName,
                item.WithdrawnAt != null,
                item.CreatedAt,
                item.StatusUpdatedAt))
            .ToListAsync(ct);
    }
}
