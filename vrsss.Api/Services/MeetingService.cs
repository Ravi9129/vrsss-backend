using System.Security.Claims;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.Common.Settings;
using vrsss.Api.DTOs.Meetings;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class MeetingService : IMeetingService
{
    private const int MaxNameLength = 100;

    private readonly IInterviewRepository _interviewRepository;
    private readonly IInterviewAttendanceRepository _interviewAttendanceRepository;
    private readonly IUserSessionService _userSessionService;
    private readonly IMeetingRoomService _meetingRoomService;
    private readonly ILiveUpdateService _liveUpdateService;
    private readonly MeetingSettings _settings;

    public MeetingService(
        IInterviewRepository interviewRepository,
        IInterviewAttendanceRepository interviewAttendanceRepository,
        IUserSessionService userSessionService,
        IMeetingRoomService meetingRoomService,
        ILiveUpdateService liveUpdateService,
        MeetingSettings settings)
    {
        _interviewRepository = interviewRepository;
        _interviewAttendanceRepository = interviewAttendanceRepository;
        _userSessionService = userSessionService;
        _meetingRoomService = meetingRoomService;
        _liveUpdateService = liveUpdateService;
        _settings = settings;
    }

    public async Task<MeetingDto> GetAsync(string meetingCode, CancellationToken ct)
    {
        var interview = await GetInterviewAsync(meetingCode, ct);
        return new MeetingDto
        {
            Round = interview.Round,
            JobTitle = interview.JobApplication.Job?.Title ?? interview.JobApplication.RoleTitle,
            ScheduledAt = interview.ScheduledAt,
            DurationMinutes = interview.DurationMinutes,
            OpensAt = OpensAt(interview),
            ClosesAt = ClosesAt(interview),
            IsCancelled = IsCancelled(interview),
            IceServers = _settings.IceServers
        };
    }

    public async Task<List<MeetingParticipantDto>> JoinAsync(
        string meetingCode, string name, string connectionId, ClaimsPrincipal? account, CancellationToken ct)
    {
        if (_meetingRoomService.Find(connectionId) is not null)
        {
            throw AppException.BadRequest("You are already in the meeting.");
        }
        var interview = await GetInterviewAsync(meetingCode, ct);
        CheckOpen(interview, DateTimeOffset.UtcNow);

        var member = account is null ? null : await _userSessionService.GetUserAsync(account.UserId(), account.SessionId(), ct);
        var displayName = member?.FullName ?? name.Trim();
        if (displayName.Length is 0 or > MaxNameLength)
        {
            throw AppException.BadRequest("Enter your name to join.");
        }

        var attendance = new InterviewAttendance
        {
            InterviewId = interview.InterviewId, ParticipantName = displayName, IsTeam = member is not null
        };
        await _interviewAttendanceRepository.AddAsync(attendance, ct);
        var participant = new MeetingParticipantDto { ConnectionId = connectionId, Name = displayName, IsTeam = member is not null };
        var others = _meetingRoomService.TryAdd(new MeetingRoomMember(meetingCode, attendance.InterviewAttendanceId, participant));
        if (others is null)
        {
            await _interviewAttendanceRepository.SetLeftAsync(attendance.InterviewAttendanceId, DateTimeOffset.UtcNow, ct);
            throw AppException.Conflict("The meeting is full.");
        }
        await _liveUpdateService.NotifyTeamAsync(LiveTopics.Interviews);
        return others;
    }

    public async Task<MeetingRoomMember?> LeaveAsync(string connectionId, CancellationToken ct)
    {
        var member = _meetingRoomService.Remove(connectionId);
        if (member is not null)
        {
            await _interviewAttendanceRepository.SetLeftAsync(member.InterviewAttendanceId, DateTimeOffset.UtcNow, ct);
            await _liveUpdateService.NotifyTeamAsync(LiveTopics.Interviews);
        }
        return member;
    }

    private async Task<Interview> GetInterviewAsync(string meetingCode, CancellationToken ct) =>
        await _interviewRepository.GetByMeetingCodeAsync(meetingCode, ct)
        ?? throw AppException.NotFound("This meeting link is not valid. Open the newest link from your email.");

    private static void CheckOpen(Interview interview, DateTimeOffset now)
    {
        if (IsCancelled(interview))
        {
            throw AppException.BadRequest("This interview was cancelled.");
        }
        if (now < OpensAt(interview))
        {
            throw AppException.BadRequest(
                $"The room opens {MeetingSettings.OpensBefore.TotalMinutes:0} minutes before the interview: {IndiaTime.Format(OpensAt(interview))}.");
        }
        if (now > ClosesAt(interview))
        {
            throw AppException.BadRequest("This interview is over.");
        }
    }

    private static bool IsCancelled(Interview interview) => interview.Status is InterviewStatus.Cancelled or InterviewStatus.NoShow;

    private static DateTimeOffset OpensAt(Interview interview) => interview.ScheduledAt - MeetingSettings.OpensBefore;

    private static DateTimeOffset ClosesAt(Interview interview) =>
        interview.ScheduledAt.AddMinutes(interview.DurationMinutes) + MeetingSettings.ClosesAfter;
}
