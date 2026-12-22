using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface ICandidateResumeRepository
{
    Task<CandidateResume?> GetAsync(int candidateId, CancellationToken ct);

    /// <summary>Name and date without the file.</summary>
    Task<CandidateResumeDto?> GetDetailsAsync(int candidateId, CancellationToken ct);

    /// <summary>Replaces the resume that the candidate had.</summary>
    Task SaveAsync(CandidateResume resume, CancellationToken ct);
    Task DeleteAsync(int candidateId, CancellationToken ct);
}
