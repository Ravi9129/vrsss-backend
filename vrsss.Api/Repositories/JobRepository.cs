using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Data;
using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _db;

    public JobRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<Job>> ListAsync(JobFilterDto filter, CancellationToken ct)
    {
        var query = WithDetails().AsNoTracking();
        if (filter.Status is { } status)
        {
            query = query.Where(job => job.Status == status);
        }
        if (filter.ClientId is { } clientId)
        {
            query = query.Where(job => job.ClientId == clientId);
        }
        if (filter.RecruiterId is { } recruiterId)
        {
            query = query.Where(job => job.RecruiterId == recruiterId);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = SearchText.ToPattern(filter.Search);
            query = query.Where(job => EF.Functions.ILike(job.Title, pattern)
                || EF.Functions.ILike(job.Department, pattern)
                || EF.Functions.ILike(job.City.Name, pattern)
                || EF.Functions.ILike(job.Client!.Name, pattern));
        }
        return NewestFirst(query).ToPageAsync(filter, ct);
    }

    public Task<PagedResult<Job>> ListOpenAsync(PublicJobFilterDto filter, DateOnly today, CancellationToken ct)
    {
        var query = Open(today).Include(job => job.City).AsQueryable();
        if (!string.IsNullOrEmpty(filter.Department))
        {
            query = query.Where(job => job.Department == filter.Department);
        }
        if (!string.IsNullOrEmpty(filter.CityName))
        {
            query = query.Where(job => job.City.Name == filter.CityName);
        }
        if (!string.IsNullOrEmpty(filter.WorkMode))
        {
            query = query.Where(job => job.WorkMode == filter.WorkMode);
        }
        if (!string.IsNullOrEmpty(filter.Experience))
        {
            query = query.Where(job => job.Experience == filter.Experience);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = SearchText.ToPattern(filter.Search);
            query = query.Where(job => EF.Functions.ILike(job.Title, pattern)
                || EF.Functions.ILike(job.Department, pattern)
                || EF.Functions.ILike(job.City.Name, pattern)
                || EF.Functions.ILike(job.Skills, pattern)
                || EF.Functions.ILike(job.Description, pattern));
        }
        return NewestFirst(query).ToPageAsync(filter, ct);
    }

    public async Task<PublicJobOptionsDto> GetOpenOptionsAsync(DateOnly today, CancellationToken ct)
    {
        var jobs = await Open(today)
            .Select(job => new { job.Title, job.Department, CityName = job.City.Name, job.WorkMode, job.Experience })
            .ToListAsync(ct);
        return new PublicJobOptionsDto
        {
            JobTitles = ToOptions(jobs.Select(job => job.Title)),
            Departments = ToOptions(jobs.Select(job => job.Department)),
            CityNames = ToOptions(jobs.Select(job => job.CityName)),
            WorkModes = ToOptions(jobs.Select(job => job.WorkMode)),
            Experiences = ToOptions(jobs.Select(job => job.Experience))
        };
    }

    public Task<List<Job>> ListAllAsync(CancellationToken ct) =>
        NewestFirst(_db.Jobs.AsNoTracking().Where(job => job.IsActive)).ToListAsync(ct);

    public Task<List<Job>> ListForRecruiterAsync(int userId, CancellationToken ct) =>
        NewestFirst(WithDetails().AsNoTracking().Where(job => job.RecruiterId == userId && job.Status != JobStatus.Closed))
            .ToListAsync(ct);

    public Task<Job?> GetActiveAsync(int jobId, CancellationToken ct) =>
        WithDetails().FirstOrDefaultAsync(job => job.JobId == jobId, ct);

    public Task AddAsync(Job job, CancellationToken ct)
    {
        _db.Jobs.Add(job);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Job job, CancellationToken ct)
    {
        // Loaded with this context, only the changed columns are saved, so two people never undo each other's changes.
        if (_db.Entry(job).State == EntityState.Detached)
        {
            _db.Jobs.Update(job);
        }
        return _db.SaveChangesAsync(ct);
    }

    private IQueryable<Job> WithDetails() =>
        _db.Jobs.Include(job => job.City).Include(job => job.Client).Include(job => job.Recruiter).Where(job => job.IsActive);

    /// <summary>The same rule as Job.AcceptsApplications, in the words of the database.</summary>
    private IQueryable<Job> Open(DateOnly today) =>
        _db.Jobs.AsNoTracking()
            .Where(job => job.IsActive && job.Status == JobStatus.Open && (job.LastDate == null || job.LastDate >= today));

    private static IQueryable<Job> NewestFirst(IQueryable<Job> query) =>
        query.OrderByDescending(job => job.CreatedAt).ThenByDescending(job => job.JobId);

    private static List<string> ToOptions(IEnumerable<string> values) =>
        [.. values.Where(value => value.Length > 0).Distinct().Order()];
}
