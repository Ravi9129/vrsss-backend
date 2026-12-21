using vrsss.Domain.Entities;

namespace vrsss.Application.DTOs;

public record SubmitApplicationDto(
    string? JobCode,
    string? RoleTitle,
    string FullName,
    string Email,
    string MobileNumber,
    string PrimarySkills,
    string? SecondarySkills,
    string HighestEducation,
    int CityId,
    string ResumeName,
    Stream Resume,
    string? BotCheck)
{
    public const int MaxResumeBytes = 5 * 1024 * 1024;
}

public record ResumeFileDto(string FileName, string ContentType, byte[] Content);

/// <summary>JobId is the public job code, which the admin screens group by.</summary>
public record ApplicationDto(
    int Id,
    string JobId,
    string JobTitle,
    string FullName,
    string Email,
    string MobileNumber,
    string PrimarySkills,
    string SecondarySkills,
    string HighestEducation,
    string CityName,
    string ResumeName,
    DateTimeOffset SubmittedAt)
{
    public static ApplicationDto From(JobApplication item) => new(
        item.Id,
        item.JobId is { } jobId ? Job.ToCode(jobId) : "",
        item.Job?.Title ?? item.RoleTitle,
        item.FullName,
        item.Email,
        item.MobileNumber,
        item.PrimarySkills,
        item.SecondarySkills,
        item.HighestEducation,
        item.City.Name,
        item.ResumeName,
        item.CreatedAt);
}
