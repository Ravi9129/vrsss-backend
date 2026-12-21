using vrsss.Api.DTOs.Applications;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class ApplicationFactory : IApplicationFactory
{
    public JobApplication Create(SubmitApplicationDto dto, int? jobId, byte[] resume) => new()
    {
        JobId = jobId,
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
