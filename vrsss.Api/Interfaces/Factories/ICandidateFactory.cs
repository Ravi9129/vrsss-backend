using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface ICandidateFactory
{
    Candidate Create(RegisterCandidateDto dto);
    void Apply(Candidate candidate, UpdateCandidateDto dto);
}
