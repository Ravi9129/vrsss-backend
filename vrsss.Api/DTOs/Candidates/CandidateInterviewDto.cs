using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Candidates;

/// <summary>An interview as the candidate sees it: no interviewer notes or feedback.</summary>
public class CandidateInterviewDto
{
    public string Round { get; set; } = "";
    public DateTimeOffset ScheduledAt { get; set; }
    public int DurationMinutes { get; set; }
    public string Mode { get; set; } = "";
    public string MeetingDetails { get; set; } = "";
    public InterviewStatus Status { get; set; }
}
