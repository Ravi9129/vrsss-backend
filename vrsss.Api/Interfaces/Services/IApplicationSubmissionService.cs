using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.JobApplications;

namespace vrsss.Api.Interfaces.Services;

/// <summary>The ways to apply on the website.</summary>
public interface IApplicationSubmissionService
{
    /// <param name="candidateId">The signed-in candidate, or null for a visitor without an account.</param>
    Task SubmitAsync(SubmitJobApplicationDto dto, int? candidateId, CancellationToken ct);

    /// <summary>One-click application with the saved profile and resume.</summary>
    Task SubmitFromProfileAsync(int candidateId, QuickApplyDto dto, CancellationToken ct);
}
