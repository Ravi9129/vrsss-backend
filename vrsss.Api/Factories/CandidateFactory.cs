using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class CandidateFactory : ICandidateFactory
{
    public Candidate Create(RegisterCandidateDto dto) => new()
    {
        FullName = dto.FullName.Trim(),
        Email = Candidate.NormalizeEmail(dto.Email),
        MobileNumber = dto.MobileNumber,
        Password = dto.Password
    };

    public void Apply(Candidate candidate, UpdateCandidateDto dto)
    {
        candidate.FullName = dto.FullName.Trim();
        candidate.MobileNumber = dto.MobileNumber;
        candidate.PrimarySkills = dto.PrimarySkills?.Trim() ?? "";
        candidate.SecondarySkills = dto.SecondarySkills?.Trim() ?? "";
        candidate.HighestEducation = dto.HighestEducation?.Trim() ?? "";
        candidate.CityId = dto.CityId;
        candidate.ExperienceYears = dto.ExperienceYears;
        candidate.NoticePeriodDays = dto.NoticePeriodDays;
        candidate.ExpectedCtc = dto.ExpectedCtc?.Trim() ?? "";
        candidate.WantsJobAlerts = dto.WantsJobAlerts;
    }
}
