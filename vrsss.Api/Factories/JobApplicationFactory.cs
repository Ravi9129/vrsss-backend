using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class JobApplicationFactory : IJobApplicationFactory
{
    public JobApplication Create(SubmitJobApplicationDto dto, int? jobId, byte[] resume, int? candidateId, string statusName) => new()
    {
        JobId = jobId,
        CandidateId = candidateId,
        StatusName = statusName,
        StatusChanges = statusName.Length > 0 ? [new ApplicationStatusChange { StatusName = statusName }] : [],
        RoleTitle = string.IsNullOrWhiteSpace(dto.JobTitle) ? "General application" : dto.JobTitle.Trim(),
        FullName = dto.FullName.Trim(),
        Email = dto.Email.Trim(),
        MobileNumber = dto.MobileNumber,
        PrimarySkills = dto.PrimarySkills.Trim(),
        SecondarySkills = dto.SecondarySkills?.Trim() ?? "",
        HighestEducation = dto.HighestEducation.Trim(),
        CityId = dto.CityId,
        ResumeName = Path.GetFileName(dto.Resume.FileName),
        Resume = new Resume { Content = resume }
    };
}
