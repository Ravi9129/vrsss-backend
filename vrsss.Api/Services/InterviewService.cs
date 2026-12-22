using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Data;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class InterviewService : IInterviewService
{
    private const int MaxCalendarDays = 62;

    private readonly IInterviewRepository _interviewRepository;
    private readonly IInterviewAttendanceRepository _interviewAttendanceRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IInterviewFactory _interviewFactory;
    private readonly IDatabaseLock _databaseLock;
    private readonly IInterviewNotifier _interviewNotifier;

    public InterviewService(
        IInterviewRepository interviewRepository,
        IInterviewAttendanceRepository interviewAttendanceRepository,
        IJobApplicationRepository jobApplicationRepository,
        IInterviewFactory interviewFactory,
        IDatabaseLock databaseLock,
        IInterviewNotifier interviewNotifier)
    {
        _interviewRepository = interviewRepository;
        _interviewAttendanceRepository = interviewAttendanceRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _interviewFactory = interviewFactory;
        _databaseLock = databaseLock;
        _interviewNotifier = interviewNotifier;
    }

    public async Task<PagedResult<InterviewDto>> ListAsync(InterviewFilterDto filter, CancellationToken ct) =>
        (await _interviewRepository.ListAsync(filter, ct)).Convert(interview => interview.ToDto());

    public Task<InterviewCountsDto> CountAsync(CancellationToken ct) => _interviewRepository.CountAsync(ct);

    public async Task<List<InterviewDto>> ListCalendarAsync(DateOnly from, DateOnly to, CancellationToken ct)
    {
        if (to < from || to.DayNumber - from.DayNumber >= MaxCalendarDays)
        {
            throw AppException.BadRequest($"Choose at most {MaxCalendarDays} days.");
        }
        var interviews = await _interviewRepository.ListBetweenAsync(IndiaTime.StartOf(from), IndiaTime.StartOf(to.AddDays(1)), ct);
        return interviews.ConvertAll(interview => interview.ToDto());
    }

    public async Task<List<InterviewAttendanceDto>> ListAttendanceAsync(int interviewId, CancellationToken ct)
    {
        await GetAsync(interviewId, ct);
        return (await _interviewAttendanceRepository.ListAsync(interviewId, ct)).ConvertAll(attendance => attendance.ToDto());
    }

    public async Task CreateAsync(SaveInterviewDto dto, CancellationToken ct)
    {
        var application = await _jobApplicationRepository.GetByIdAsync(dto.JobApplicationId, ct)
            ?? throw AppException.BadRequest("Select a candidate from the list.");
        var interview = _interviewFactory.Create(dto);
        await SaveAsync(interview, application, () => _interviewRepository.AddAsync(interview, ct), ct);

        if (IsComing(interview))
        {
            await _interviewNotifier.ScheduledAsync(interview, application, isChange: false, ct);
        }
        else
        {
            await _interviewNotifier.ChangedAsync(application);
        }
    }

    public async Task UpdateAsync(int interviewId, SaveInterviewDto dto, CancellationToken ct)
    {
        var interview = await GetAsync(interviewId, ct);
        var application = interview.JobApplication;
        var wasComing = IsComing(interview);
        var before = CandidateView(interview);
        _interviewFactory.Apply(interview, dto);
        await SaveAsync(interview, application, () => _interviewRepository.UpdateAsync(interview, ct), ct);

        if (IsComing(interview) && (!wasComing || CandidateView(interview) != before))
        {
            await _interviewNotifier.ScheduledAsync(interview, application, isChange: true, ct);
        }
        else if (wasComing && interview.Status == InterviewStatus.Cancelled)
        {
            await _interviewNotifier.CancelledAsync(interview, application, ct);
        }
        else
        {
            await _interviewNotifier.ChangedAsync(application);
        }
    }

    public async Task DeleteAsync(int interviewId, CancellationToken ct)
    {
        var interview = await GetAsync(interviewId, ct);
        await _interviewRepository.DeleteAsync(interview, ct);
        if (IsComing(interview))
        {
            await _interviewNotifier.CancelledAsync(interview, interview.JobApplication, ct);
        }
        else
        {
            await _interviewNotifier.ChangedAsync(interview.JobApplication);
        }
    }

    private async Task<Interview> GetAsync(int interviewId, CancellationToken ct) =>
        await _interviewRepository.GetByIdAsync(interviewId, ct) ?? throw AppException.NotFound("This interview no longer exists.");

    private async Task SaveAsync(Interview interview, JobApplication application, Func<Task> save, CancellationToken ct)
    {
        if (interview.Status != InterviewStatus.Scheduled)
        {
            await save();
            return;
        }
        application.EnsureNotWithdrawn();
        await _databaseLock.RunAloneAsync("interview times", async () =>
        {
            await EnsureFreeAsync(interview, application, ct);
            await save();
        }, ct);
    }

    private async Task EnsureFreeAsync(Interview interview, JobApplication application, CancellationToken ct)
    {
        if (await _interviewRepository.FindClashAsync(interview, application.Email, ct) is not { } clash)
        {
            return;
        }
        var isSameInterviewer = clash.Interviewer.Equals(interview.Interviewer, StringComparison.OrdinalIgnoreCase);
        var busy = isSameInterviewer ? clash.Interviewer : clash.JobApplication.FullName;
        throw AppException.Conflict(
            $"{busy} already has an interview at this time: {clash.Round}, {IndiaTime.Format(clash.ScheduledAt)}, {clash.DurationMinutes} minutes.");
    }

    /// <summary>The details that the candidate got by email. Only a change of these is worth another one.</summary>
    private static (string, DateTimeOffset, int, string, string, string?) CandidateView(Interview interview) =>
        (interview.Round, interview.ScheduledAt, interview.DurationMinutes, interview.Mode, interview.MeetingDetails, interview.MeetingCode);

    private static bool IsComing(Interview interview) =>
        interview.Status == InterviewStatus.Scheduled
        && interview.ScheduledAt.AddMinutes(interview.DurationMinutes) > DateTimeOffset.UtcNow;
}
