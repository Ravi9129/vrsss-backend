namespace vrsss.Api.DTOs.Interviews;

public class InterviewAttendanceDto
{
    public string ParticipantName { get; set; } = "";
    public bool IsTeam { get; set; }
    public DateTimeOffset JoinedAt { get; set; }
    public DateTimeOffset? LeftAt { get; set; }
}
