using vrsss.Application.DTOs.Applications;
using vrsss.Domain.Entities;

namespace vrsss.Application.Mappings;

public static class ApplicationMappings
{
    public static ApplicationDto ToDto(this JobApplication application) => new()
    {
        Id = application.Id,
        JobId = application.JobId is { } jobId ? Job.ToCode(jobId) : "",
        JobTitle = application.Job?.Title ?? application.RoleTitle,
        FullName = application.FullName,
        Email = application.Email,
        MobileNumber = application.MobileNumber,
        PrimarySkills = application.PrimarySkills,
        SecondarySkills = application.SecondarySkills,
        HighestEducation = application.HighestEducation,
        CityName = application.City.Name,
        ResumeName = application.ResumeName,
        SubmittedAt = application.CreatedAt
    };
}
