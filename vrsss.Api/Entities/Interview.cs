using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

/// <summary>One interview round of a job application.</summary>
public class Interview
{
    public int InterviewId { get; set; }
    public int JobApplicationId { get; set; }
    public JobApplication JobApplication { get; set; } = null!;

    /// <summary>Such as "Technical round 1" or "HR round".</summary>
    public string Round { get; set; } = "";
    public DateTimeOffset ScheduledAt { get; set; }
    public int DurationMinutes { get; set; }

    /// <summary>A value of the InterviewMode job master.</summary>
    public string Mode { get; set; } = "";
    public string Interviewer { get; set; } = "";

    /// <summary>Meeting link or address.</summary>
    public string MeetingDetails { get; set; } = "";

    /// <summary>The secret part of the link to the VRSSS video room; empty when the interview takes place elsewhere.</summary>
    public string? MeetingCode { get; set; }
    public InterviewResponse CandidateResponse { get; set; } = InterviewResponse.Waiting;

    /// <summary>The time the candidate asked for instead.</summary>
    public DateTimeOffset? RequestedTime { get; set; }
    public string ResponseNote { get; set; } = "";
    public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
    public string Feedback { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
