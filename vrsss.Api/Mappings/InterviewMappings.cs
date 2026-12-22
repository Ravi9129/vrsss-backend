using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;
using vrsss.Api.Enums;

namespace vrsss.Api.Mappings;

public static class InterviewMappings
{
    public static InterviewDto ToDto(this Interview interview) => new()
    {
        InterviewId = interview.InterviewId,
        JobApplicationId = interview.JobApplicationId,
        CandidateName = interview.JobApplication.FullName,
        CandidateEmail = interview.JobApplication.Email,
        CandidateMobileNumber = interview.JobApplication.MobileNumber,
        JobTitle = interview.JobApplication.Job?.Title ?? interview.JobApplication.RoleTitle,
        Round = interview.Round,
        ScheduledAt = interview.ScheduledAt,
        DurationMinutes = interview.DurationMinutes,
        Mode = interview.Mode,
        Interviewer = interview.Interviewer,
        MeetingDetails = interview.MeetingDetails,
        MeetingPath = interview.ToMeetingPath(),
        CandidateResponse = interview.CandidateResponse,
        RequestedTime = interview.RequestedTime,
        ResponseNote = interview.ResponseNote,
        Status = interview.Status,
        Feedback = interview.Feedback
    };

    public static CandidateInterviewDto ToCandidateDto(this Interview interview) => new()
    {
        InterviewId = interview.InterviewId,
        Round = interview.Round,
        ScheduledAt = interview.ScheduledAt,
        DurationMinutes = interview.DurationMinutes,
        Mode = interview.Mode,
        MeetingDetails = interview.MeetingDetails,
        MeetingPath = interview.ToMeetingPath(),
        CandidateResponse = interview.CandidateResponse,
        RequestedTime = interview.RequestedTime,
        Status = interview.Status
    };

    public static InterviewScorecardDto ToDto(this InterviewScorecard scorecard) => new()
    {
        InterviewScorecardId = scorecard.InterviewScorecardId,
        ReviewerId = scorecard.ReviewerId,
        ReviewerName = scorecard.ReviewerName,
        TechnicalRating = scorecard.TechnicalRating,
        CommunicationRating = scorecard.CommunicationRating,
        ProblemSolvingRating = scorecard.ProblemSolvingRating,
        Recommendation = scorecard.Recommendation,
        Comment = scorecard.Comment,
        UpdatedAt = scorecard.UpdatedAt
    };

    public static InterviewAttendanceDto ToDto(this InterviewAttendance attendance) => new()
    {
        ParticipantName = attendance.ParticipantName,
        IsTeam = attendance.IsTeam,
        JoinedAt = attendance.JoinedAt,
        LeftAt = attendance.LeftAt
    };

    /// <summary>The website page of the video room, or empty.</summary>
    public static string ToMeetingPath(this Interview interview) =>
        interview.MeetingCode is { } code ? $"/meeting/{code}" : "";
}
