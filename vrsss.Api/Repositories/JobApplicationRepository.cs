using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Data;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class JobApplicationRepository : IJobApplicationRepository
{
    private readonly AppDbContext _db;

    public JobApplicationRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<JobApplication>> ListAsync(JobApplicationFilterDto filter, CancellationToken ct)
    {
        var query = WithDetails();
        if (filter.JobId is { } jobId)
        {
            query = query.Where(item => item.JobId == jobId);
        }
        if (!string.IsNullOrEmpty(filter.StatusName))
        {
            query = query.Where(item => item.StatusName == filter.StatusName);
        }
        if (filter.RecruiterId is { } recruiterId)
        {
            query = query.Where(item => (item.RecruiterId ?? item.Job!.RecruiterId) == recruiterId);
        }
        if (filter.HideWithdrawn)
        {
            query = query.Where(item => item.WithdrawnAt == null);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = SearchText.ToPattern(filter.Search);
            query = query.Where(item => EF.Functions.ILike(item.FullName, pattern)
                || EF.Functions.ILike(item.Email, pattern)
                || EF.Functions.ILike(item.MobileNumber, pattern)
                || EF.Functions.ILike(item.PrimarySkills, pattern)
                || EF.Functions.ILike(item.SecondarySkills, pattern)
                || EF.Functions.ILike(item.City.Name, pattern));
        }

        var sorted = filter.Sort == ApplicationSort.Rating
            ? query.OrderByDescending(item => _db.InterviewScorecards
                    .Where(scorecard => scorecard.Interview.JobApplicationId == item.JobApplicationId)
                    .Average(scorecard => (double?)(scorecard.TechnicalRating + scorecard.CommunicationRating
                        + scorecard.ProblemSolvingRating)) ?? 0)
                .ThenByDescending(item => item.CreatedAt)
            : query.OrderByDescending(item => item.CreatedAt);
        return sorted.ThenByDescending(item => item.JobApplicationId).ToPageAsync(filter, ct);
    }

    public Task<List<JobApplication>> ListForRecruiterAsync(
        int userId, IReadOnlyCollection<string> finalStatusNames, CancellationToken ct) =>
        WithDetails()
            .Where(item => (item.RecruiterId ?? item.Job!.RecruiterId) == userId
                && item.WithdrawnAt == null && !finalStatusNames.Contains(item.StatusName))
            .OrderBy(item => item.CreatedAt)
            .Take(100)
            .ToListAsync(ct);

    public Task<JobApplication?> GetWithResumeAsync(int jobApplicationId, CancellationToken ct) =>
        _db.JobApplications.AsNoTracking().Include(item => item.Resume)
            .FirstOrDefaultAsync(item => item.JobApplicationId == jobApplicationId, ct);

    public Task<JobApplication?> GetByIdAsync(int jobApplicationId, CancellationToken ct) =>
        _db.JobApplications.Include(item => item.Job)
            .FirstOrDefaultAsync(item => item.JobApplicationId == jobApplicationId, ct);

    public Task<List<JobApplication>> ListForCandidateAsync(int candidateId, CancellationToken ct) =>
        _db.JobApplications.AsNoTracking()
            .Include(item => item.Job)
            .Include(item => item.City)
            .Include(item => item.StatusChanges.OrderBy(change => change.ChangedAt))
            .Where(item => item.CandidateId == candidateId)
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync(ct);

    public Task<bool> ExistsForJobAsync(int jobId, string email, int? candidateId, CancellationToken ct) =>
        _db.JobApplications.AnyAsync(
            item => item.JobId == jobId && item.WithdrawnAt == null
                && (item.Email.ToLower() == email.ToLower() || (candidateId != null && item.CandidateId == candidateId)), ct);

    public Task<bool> ExistsAsync(int jobApplicationId, CancellationToken ct) =>
        _db.JobApplications.AnyAsync(item => item.JobApplicationId == jobApplicationId, ct);

    public Task<bool> StatusIsUsedAsync(string statusName, CancellationToken ct) =>
        _db.JobApplications.AnyAsync(item => item.StatusName == statusName, ct);

    public Task<List<ApplicationStatusChange>> ListStatusChangesAsync(int jobApplicationId, CancellationToken ct) =>
        _db.ApplicationStatusChanges.AsNoTracking()
            .Where(change => change.JobApplicationId == jobApplicationId)
            .OrderBy(change => change.ChangedAt)
            .ToListAsync(ct);

    public async Task<Dictionary<int, JobProgress>> CountByJobAsync(
        IReadOnlyCollection<int> jobIds, IReadOnlyCollection<string> hiredStatusNames, CancellationToken ct)
    {
        var rows = await _db.JobApplications
            .Where(item => item.JobId != null && jobIds.Contains(item.JobId.Value))
            .GroupBy(item => item.JobId!.Value)
            .Select(group => new
            {
                JobId = group.Key,
                Applicants = group.Count(),
                Hired = group.Count(item => item.WithdrawnAt == null && hiredStatusNames.Contains(item.StatusName))
            })
            .ToListAsync(ct);
        return rows.ToDictionary(row => row.JobId, row => new JobProgress(row.JobId, row.Applicants, row.Hired));
    }

    public Task<Dictionary<int, double>> AverageRatingsAsync(IReadOnlyCollection<int> jobApplicationIds, CancellationToken ct) =>
        _db.InterviewScorecards
            .Where(scorecard => jobApplicationIds.Contains(scorecard.Interview.JobApplicationId))
            .GroupBy(scorecard => scorecard.Interview.JobApplicationId)
            .Select(group => new
            {
                JobApplicationId = group.Key,
                Rating = group.Average(scorecard =>
                    (scorecard.TechnicalRating + scorecard.CommunicationRating + scorecard.ProblemSolvingRating) / 3.0)
            })
            .ToDictionaryAsync(row => row.JobApplicationId, row => Math.Round(row.Rating, 1), ct);

    public Task AddAsync(JobApplication application, CancellationToken ct)
    {
        _db.JobApplications.Add(application);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(JobApplication application, CancellationToken ct)
    {
        if (_db.Entry(application).State == EntityState.Detached)
        {
            _db.JobApplications.Update(application);
        }
        return _db.SaveChangesAsync(ct);
    }

    public async Task WithdrawAsync(JobApplication application, DateTimeOffset now, CancellationToken ct)
    {
        application.WithdrawnAt = now;
        var interviews = await _db.Interviews
            .Where(interview => interview.JobApplicationId == application.JobApplicationId
                && interview.Status == InterviewStatus.Scheduled)
            .ToListAsync(ct);
        interviews.ForEach(interview => interview.Status = InterviewStatus.Cancelled);
        var offers = await _db.Offers
            .Where(offer => offer.JobApplicationId == application.JobApplicationId
                && (offer.Status == OfferStatus.Sent || offer.Status == OfferStatus.Accepted))
            .ToListAsync(ct);
        offers.ForEach(offer => offer.Status = OfferStatus.Withdrawn);
        await _db.SaveChangesAsync(ct);
    }

    private IQueryable<JobApplication> WithDetails() =>
        _db.JobApplications.AsNoTracking()
            .Include(item => item.Job).ThenInclude(job => job!.Recruiter)
            .Include(item => item.City)
            .Include(item => item.Recruiter);
}
