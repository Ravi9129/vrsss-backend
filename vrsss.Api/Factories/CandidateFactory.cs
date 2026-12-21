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
}
