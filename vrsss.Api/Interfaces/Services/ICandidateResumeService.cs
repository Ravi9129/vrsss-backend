using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.JobApplications;

namespace vrsss.Api.Interfaces.Services;

public interface ICandidateResumeService
{
    /// <summary>Null when no resume is saved.</summary>
    Task<CandidateResumeDto?> GetDetailsAsync(int candidateId, CancellationToken ct);
    Task<ResumeFileDto> DownloadAsync(int candidateId, CancellationToken ct);
    Task<CandidateResumeDto> SaveAsync(int candidateId, IFormFile file, CancellationToken ct);
    Task DeleteAsync(int candidateId, CancellationToken ct);
}
