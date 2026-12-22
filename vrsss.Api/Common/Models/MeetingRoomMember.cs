using vrsss.Api.DTOs.Meetings;

namespace vrsss.Api.Common.Models;

/// <summary>One browser in a video room.</summary>
public record MeetingRoomMember(string MeetingCode, int InterviewAttendanceId, MeetingParticipantDto Participant);
