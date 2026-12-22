using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class JobApplicationFactory : IJobApplicationFactory
{
    public JobApplication Create(SubmitJobApplicationDto dto, int? jobId, byte[] resume, Candidate? candidate) => new()
    {
        JobId = jobId,
        CandidateId = candidate?.CandidateId,
        RoleTitle = string.IsNullOrWhiteSpace(dto.JobTitle) ? "General application" : dto.JobTitle.Trim(),
        FullName = dto.FullName.Trim(),
        Email = dto.Email.Trim(),
        MobileNumber = dto.MobileNumber,
        PrimarySkills = dto.PrimarySkills.Trim(),
        SecondarySkills = dto.SecondarySkills?.Trim() ?? "",
        HighestEducation = dto.HighestEducation.Trim(),
        CityId = dto.CityId,
        ExperienceYears = candidate?.ExperienceYears,
        NoticePeriodDays = candidate?.NoticePeriodDays,
        ExpectedCtc = candidate?.ExpectedCtc ?? "",
        ResumeName = Path.GetFileName(dto.Resume.FileName),
        Resume = new Resume { Content = resume }
    };

    public JobApplication CreateFromProfile(Candidate candidate, CandidateResume resume, Job job) => new()
    {
        JobId = job.JobId,
        CandidateId = candidate.CandidateId,
        RoleTitle = job.Title,
        FullName = candidate.FullName,
        Email = candidate.Email,
        MobileNumber = candidate.MobileNumber,
        PrimarySkills = candidate.PrimarySkills,
        SecondarySkills = candidate.SecondarySkills,
        HighestEducation = candidate.HighestEducation,
        CityId = candidate.CityId!.Value,
        ExperienceYears = candidate.ExperienceYears,
        NoticePeriodDays = candidate.NoticePeriodDays,
        ExpectedCtc = candidate.ExpectedCtc,
        ResumeName = resume.FileName,
        Resume = new Resume { Content = resume.Content }
    };
}
