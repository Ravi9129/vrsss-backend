using System.Buffers.Text;
using System.Security.Cryptography;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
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
        var scheduledAt = dto.ScheduledAt.ToUniversalTime();
        if (interview.ScheduledAt != scheduledAt)
        {
            // The candidate answered to the old time.
            interview.ScheduledAt = scheduledAt;
            interview.CandidateResponse = InterviewResponse.Waiting;
            interview.RequestedTime = null;
            interview.ResponseNote = "";
        }
        interview.DurationMinutes = dto.DurationMinutes;
        interview.Mode = dto.Mode.Trim();
        interview.Interviewer = dto.Interviewer.Trim();
        interview.MeetingDetails = dto.MeetingDetails?.Trim() ?? "";
        // An existing link stays, because it is already in the candidate's inbox.
        interview.MeetingCode = dto.UseVideoRoom ? interview.MeetingCode ?? CreateMeetingCode() : null;
        interview.Status = dto.Status;
        interview.Feedback = dto.Feedback?.Trim() ?? "";
    }

    /// <summary>Whoever has the link can join, so the code is too long to guess.</summary>
    private static string CreateMeetingCode() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(18));
}
