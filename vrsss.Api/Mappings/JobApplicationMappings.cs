using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class JobApplicationMappings
{
    public static JobApplicationDto ToDto(this JobApplication application, double? averageRating = null) => new()
    {
        JobApplicationId = application.JobApplicationId,
        JobCode = application.JobId is { } jobId ? Job.ToCode(jobId) : "",
        JobTitle = application.Job?.Title ?? application.RoleTitle,
        FullName = application.FullName,
        Email = application.Email,
        MobileNumber = application.MobileNumber,
        PrimarySkills = application.PrimarySkills,
        SecondarySkills = application.SecondarySkills,
        HighestEducation = application.HighestEducation,
        CityName = application.City.Name,
        ResumeName = application.ResumeName,
        SubmittedAt = application.CreatedAt,
        StatusName = application.StatusName,
        StatusUpdatedAt = application.StatusUpdatedAt,
        ExperienceYears = application.ExperienceYears,
        NoticePeriodDays = application.NoticePeriodDays,
        ExpectedCtc = application.ExpectedCtc,
        WithdrawnAt = application.WithdrawnAt,
        RecruiterId = application.RecruiterId,
        RecruiterName = application.Recruiter?.FullName ?? application.Job?.Recruiter?.FullName ?? "",
        AverageRating = averageRating,
        HasCandidateAccount = application.CandidateId is not null
    };
}
