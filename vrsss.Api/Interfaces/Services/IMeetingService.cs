using System.Security.Claims;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Meetings;

namespace vrsss.Api.Interfaces.Services;

/// <summary>The rules of the video room: which link is valid and when it opens.</summary>
public interface IMeetingService
{
    Task<MeetingDto> GetAsync(string meetingCode, CancellationToken ct);

    /// <summary>Lets a person in, writes the attendance and returns the people who are already there.</summary>
    Task<List<MeetingParticipantDto>> JoinAsync(
        string meetingCode, string name, string connectionId, ClaimsPrincipal? account, CancellationToken ct);

    /// <summary>Null when this browser was in no room.</summary>
    Task<MeetingRoomMember?> LeaveAsync(string connectionId, CancellationToken ct);
}
