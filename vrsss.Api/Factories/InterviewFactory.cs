using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class InterviewFactory : IInterviewFactory
{
    public Interview Create(SaveInterviewDto dto)
    {
        var interview = new Interview { JobApplicationId = dto.JobApplicationId };
        Apply(interview, dto);
        return interview;
    }

    /// <summary>The candidate of an interview never changes; everything else can.</summary>
    public void Apply(Interview interview, SaveInterviewDto dto)
    {
        interview.Round = dto.Round.Trim();
        interview.ScheduledAt = dto.ScheduledAt.ToUniversalTime();
        interview.DurationMinutes = dto.DurationMinutes;
        interview.Mode = dto.Mode.Trim();
        interview.Interviewer = dto.Interviewer.Trim();
        interview.MeetingDetails = dto.MeetingDetails?.Trim() ?? "";
        interview.Status = dto.Status;
        interview.Feedback = dto.Feedback?.Trim() ?? "";
    }
}
