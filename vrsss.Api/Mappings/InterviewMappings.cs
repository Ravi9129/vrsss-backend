using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;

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
        Status = interview.Status,
        Feedback = interview.Feedback
    };
}
