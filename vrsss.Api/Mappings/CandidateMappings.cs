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
        MobileNumber = candidate.MobileNumber,
        PrimarySkills = candidate.PrimarySkills,
        SecondarySkills = candidate.SecondarySkills,
        HighestEducation = candidate.HighestEducation,
        CityId = candidate.CityId,
        ExperienceYears = candidate.ExperienceYears,
        NoticePeriodDays = candidate.NoticePeriodDays,
        ExpectedCtc = candidate.ExpectedCtc,
        WantsJobAlerts = candidate.WantsJobAlerts
    };

    public static ApplicationStatusChangeDto ToDto(this ApplicationStatusChange change) =>
        new() { StatusName = change.StatusName, ChangedAt = change.ChangedAt };

    public static CandidateApplicationDto ToCandidateDto(this JobApplication application, IEnumerable<Interview> interviews, Offer? offer) => new()
    {
        JobApplicationId = application.JobApplicationId,
        JobCode = application.JobId is { } jobId ? Job.ToCode(jobId) : "",
        JobTitle = application.Job?.Title ?? application.RoleTitle,
        CityName = application.City.Name,
        SubmittedAt = application.CreatedAt,
        StatusName = application.StatusName,
        StatusUpdatedAt = application.StatusUpdatedAt,
        History = application.StatusChanges.ConvertAll(change => change.ToDto()),
        WithdrawnAt = application.WithdrawnAt,
        Offer = offer?.ToCandidateDto(),
        Interviews = interviews
            .Where(interview => interview.JobApplicationId == application.JobApplicationId)
            .Select(interview => interview.ToCandidateDto())
            .ToList()
    };
}
