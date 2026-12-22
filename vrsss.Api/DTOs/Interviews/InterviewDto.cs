using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Interviews;

public class InterviewDto
{
    public int InterviewId { get; set; }
    public int JobApplicationId { get; set; }
    public string CandidateName { get; set; } = "";
    public string CandidateEmail { get; set; } = "";
    public string CandidateMobileNumber { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public string Round { get; set; } = "";
    public DateTimeOffset ScheduledAt { get; set; }
    public int DurationMinutes { get; set; }
    public string Mode { get; set; } = "";
    public string Interviewer { get; set; } = "";
    public string MeetingDetails { get; set; } = "";

    /// <summary>The page of the VRSSS video room; empty when the interview takes place elsewhere.</summary>
    public string MeetingPath { get; set; } = "";
    public InterviewResponse CandidateResponse { get; set; }
    public DateTimeOffset? RequestedTime { get; set; }
    public string ResponseNote { get; set; } = "";
    public InterviewStatus Status { get; set; }
    public string Feedback { get; set; } = "";
}
