using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class CandidateMappings
{
    public static CandidateDto ToDto(this Candidate candidate) => new()
    {
        CandidateId = candidate.CandidateId,
        FullName = candidate.FullName,
        Email = candidate.Email,
        MobileNumber = candidate.MobileNumber
    };

    public static CandidateApplicationDto ToCandidateDto(this JobApplication application, IEnumerable<Interview> interviews) => new()
    {
        JobApplicationId = application.JobApplicationId,
        JobCode = application.JobId is { } jobId ? Job.ToCode(jobId) : "",
        JobTitle = application.Job?.Title ?? application.RoleTitle,
        CityName = application.City.Name,
        SubmittedAt = application.CreatedAt,
        StatusName = application.StatusName,
        StatusUpdatedAt = application.StatusUpdatedAt,
        History = application.StatusChanges
            .Select(change => new ApplicationStatusChangeDto { StatusName = change.StatusName, ChangedAt = change.ChangedAt })
            .ToList(),
        Interviews = interviews
            .Where(interview => interview.JobApplicationId == application.JobApplicationId)
            .Select(interview => new CandidateInterviewDto
            {
                Round = interview.Round,
                ScheduledAt = interview.ScheduledAt,
                DurationMinutes = interview.DurationMinutes,
                Mode = interview.Mode,
                MeetingDetails = interview.MeetingDetails,
                Status = interview.Status
            })
            .ToList()
    };
}
