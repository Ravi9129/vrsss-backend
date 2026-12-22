using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Data;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class InterviewRepository : IInterviewRepository
{
    private readonly AppDbContext _db;

    public InterviewRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<Interview>> ListAsync(InterviewFilterDto filter, CancellationToken ct)
    {
        var query = InView(WithDetails().AsNoTracking(), filter.View);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = SearchText.ToPattern(filter.Search);
            query = query.Where(interview => EF.Functions.ILike(interview.JobApplication.FullName, pattern)
                || EF.Functions.ILike(interview.Interviewer, pattern)
                || EF.Functions.ILike(interview.Round, pattern));
        }
        var sorted = filter.View is InterviewView.Past or InterviewView.All
            ? query.OrderByDescending(interview => interview.ScheduledAt)
            : query.OrderBy(interview => interview.ScheduledAt);
        return sorted.ThenBy(interview => interview.InterviewId).ToPageAsync(filter, ct);
    }

    public async Task<InterviewCountsDto> CountAsync(CancellationToken ct) => new()
    {
        Today = await InView(_db.Interviews, InterviewView.Today).CountAsync(ct),
        Upcoming = await InView(_db.Interviews, InterviewView.Upcoming).CountAsync(ct),
        Past = await InView(_db.Interviews, InterviewView.Past).CountAsync(ct),
        All = await _db.Interviews.CountAsync(ct)
    };

    public Task<List<Interview>> ListBetweenAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken ct) =>
        WithDetails().AsNoTracking()
            .Where(interview => interview.ScheduledAt >= from && interview.ScheduledAt < to)
            .OrderBy(interview => interview.ScheduledAt)
            .ToListAsync(ct);

    public Task<List<Interview>> ListForRecruiterAsync(int userId, string fullName, CancellationToken ct) =>
        InView(WithDetails().AsNoTracking(), InterviewView.Upcoming)
            .Where(interview => interview.Interviewer.ToLower() == fullName.ToLower()
                || (interview.JobApplication.RecruiterId ?? interview.JobApplication.Job!.RecruiterId) == userId)
            .OrderBy(interview => interview.ScheduledAt)
            .Take(50)
            .ToListAsync(ct);

    public Task<List<Interview>> ListForCandidateAsync(int candidateId, CancellationToken ct) =>
        _db.Interviews.AsNoTracking()
            .Where(interview => interview.JobApplication.CandidateId == candidateId)
            .OrderBy(interview => interview.ScheduledAt)
            .ToListAsync(ct);

    public Task<Interview?> FindClashAsync(Interview interview, string candidateEmail, CancellationToken ct)
    {
        var interviewId = interview.InterviewId;
        var interviewer = interview.Interviewer.ToLower();
        var email = candidateEmail.ToLower();
        var start = interview.ScheduledAt;
        var end = start.AddMinutes(interview.DurationMinutes);
        return _db.Interviews.AsNoTracking()
            .Include(other => other.JobApplication)
            .Where(other => other.InterviewId != interviewId && other.Status == InterviewStatus.Scheduled
                && (other.Interviewer.ToLower() == interviewer || other.JobApplication.Email.ToLower() == email)
                && other.ScheduledAt < end && other.ScheduledAt.AddMinutes(other.DurationMinutes) > start)
            .OrderBy(other => other.ScheduledAt)
            .FirstOrDefaultAsync(ct);
    }

    public Task<Interview?> GetByIdAsync(int interviewId, CancellationToken ct) =>
        WithDetails().FirstOrDefaultAsync(interview => interview.InterviewId == interviewId, ct);

    public Task<Interview?> GetByMeetingCodeAsync(string meetingCode, CancellationToken ct) =>
        WithDetails().AsNoTracking().FirstOrDefaultAsync(interview => interview.MeetingCode == meetingCode, ct);

    public Task AddAsync(Interview interview, CancellationToken ct)
    {
        _db.Interviews.Add(interview);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Interview interview, CancellationToken ct)
    {
        if (_db.Entry(interview).State == EntityState.Detached)
        {
            _db.Interviews.Update(interview);
        }
        return _db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(Interview interview, CancellationToken ct)
    {
        _db.Interviews.Remove(interview);
        return _db.SaveChangesAsync(ct);
    }

    private IQueryable<Interview> WithDetails() =>
        _db.Interviews.Include(interview => interview.JobApplication).ThenInclude(application => application.Job);

    /// <summary>An interview stays in "upcoming" until its planned end, so a running one is easy to find.</summary>
    private static IQueryable<Interview> InView(IQueryable<Interview> query, InterviewView view)
    {
        var now = DateTimeOffset.UtcNow;
        var dayStart = IndiaTime.StartOf(IndiaTime.Today());
        var dayEnd = dayStart.AddDays(1);
        return view switch
        {
            InterviewView.Today => query.Where(interview => interview.ScheduledAt >= dayStart && interview.ScheduledAt < dayEnd),
            InterviewView.Upcoming => query.Where(interview => interview.Status == InterviewStatus.Scheduled
                && interview.ScheduledAt.AddMinutes(interview.DurationMinutes) > now),
            InterviewView.Past => query.Where(interview => interview.Status != InterviewStatus.Scheduled
                || interview.ScheduledAt.AddMinutes(interview.DurationMinutes) <= now),
            _ => query
        };
    }
}
