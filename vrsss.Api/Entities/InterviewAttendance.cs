namespace vrsss.Api.Entities;

/// <summary>One person who joined the video room of an interview.</summary>
public class InterviewAttendance
{
    public int InterviewAttendanceId { get; set; }
    public int InterviewId { get; set; }
    public string ParticipantName { get; set; } = "";

    /// <summary>True for a signed-in team member. Anyone else typed the name themselves.</summary>
    public bool IsTeam { get; set; }
    public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LeftAt { get; set; }
}
