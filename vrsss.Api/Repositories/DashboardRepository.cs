using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.DTOs.Dashboard;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _db;

    public DashboardRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardCountDto> CountJobsAsync(DateTimeOffset newSince, CancellationToken ct)
    {
        var jobs = _db.Jobs.Where(job => job.IsActive && job.Status == JobStatus.Open);
        return new() { Total = await jobs.CountAsync(ct), Part = await jobs.CountAsync(job => job.CreatedAt >= newSince, ct) };
    }

    public async Task<DashboardCountDto> CountApplicationsAsync(DateTimeOffset newSince, CancellationToken ct) => new()
    {
        Total = await _db.JobApplications.CountAsync(ct),
        Part = await _db.JobApplications.CountAsync(item => item.CreatedAt >= newSince, ct)
    };

    public async Task<DashboardCountDto> CountEnquiriesAsync(DateTimeOffset newSince, CancellationToken ct) => new()
    {
        Total = await _db.ContactEnquiries.CountAsync(ct),
        Part = await _db.ContactEnquiries.CountAsync(item => item.CreatedAt >= newSince, ct)
    };

    public async Task<DashboardCountDto> CountClientsAsync(CancellationToken ct)
    {
        var clients = _db.Clients.Where(client => client.IsActive);
        return new()
        {
            Total = await clients.CountAsync(ct),
            Part = await clients.CountAsync(client => client.Status == ClientStatus.Active, ct)
        };
    }

    public async Task<DashboardCountDto> CountTeamAsync(CancellationToken ct) => new()
    {
        Total = await _db.Users.CountAsync(ct),
        Part = await _db.Users.CountAsync(user => user.Status == UserStatus.Inactive, ct)
    };
}
