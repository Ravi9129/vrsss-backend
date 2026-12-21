using vrsss.Application.DTOs.Applications;
using vrsss.Application.Interfaces.Factories;
using vrsss.Domain.Entities;

namespace vrsss.Application.Factories;

public class ApplicationFactory : IApplicationFactory
{
    public JobApplication Create(SubmitApplicationDto dto, int? jobId, byte[] resume) => new()
    {
        JobId = jobId,
        RoleTitle = string.IsNullOrWhiteSpace(dto.RoleTitle) ? "General application" : dto.RoleTitle.Trim(),
        FullName = dto.FullName.Trim(),
        Email = dto.Email.Trim(),
        MobileNumber = dto.MobileNumber,
        PrimarySkills = dto.PrimarySkills.Trim(),
        SecondarySkills = dto.SecondarySkills?.Trim() ?? "",
        HighestEducation = dto.HighestEducation.Trim(),
        CityId = dto.CityId,
        ResumeName = Path.GetFileName(dto.ResumeName),
        Resume = new Resume { Content = resume }
    };
}
