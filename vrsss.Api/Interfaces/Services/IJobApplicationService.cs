using vrsss.Api.DTOs.JobApplications;

namespace vrsss.Api.Interfaces.Services;

public interface IJobApplicationService
{
    Task<List<JobApplicationDto>> ListAsync(CancellationToken ct);
    Task<ResumeFileDto> GetResumeAsync(int jobApplicationId, CancellationToken ct);
    /// <param name="candidateId">The signed-in candidate, or null for a visitor without an account.</param>
    Task SubmitAsync(SubmitJobApplicationDto dto, int? candidateId, CancellationToken ct);

    /// <summary>Also adds the step to the history that the candidate sees.</summary>
    Task ChangeStatusAsync(int jobApplicationId, ChangeApplicationStatusDto dto, CancellationToken ct);
}
