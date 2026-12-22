using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.JobApplications;

namespace vrsss.Api.Interfaces.Services;

public interface IJobApplicationService
{
    Task<PagedResult<JobApplicationDto>> ListAsync(JobApplicationFilterDto filter, CancellationToken ct);

    /// <summary>One column per application status, without applications that were taken back.</summary>
    Task<List<PipelineColumnDto>> ListPipelineAsync(int? jobId, CancellationToken ct);
    Task<ResumeFileDto> GetResumeAsync(int jobApplicationId, CancellationToken ct);

    /// <summary>Every status the application had, oldest first.</summary>
    Task<List<ApplicationStatusChangeDto>> ListHistoryAsync(int jobApplicationId, CancellationToken ct);

    /// <summary>Also adds the step to the history that the candidate sees.</summary>
    Task ChangeStatusAsync(int jobApplicationId, ChangeApplicationStatusDto dto, CancellationToken ct);
    Task AssignRecruiterAsync(int jobApplicationId, AssignRecruiterDto dto, CancellationToken ct);
}
