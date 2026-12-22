using vrsss.Api.DTOs.Candidates;

namespace vrsss.Api.Interfaces.Services;

public interface ICandidateApplicationService
{
    /// <summary>The candidate's applications with their history, interviews and offer.</summary>
    Task<List<CandidateApplicationDto>> ListMineAsync(int candidateId, CancellationToken ct);

    /// <summary>Takes an application back. Its coming interviews and open offer end too.</summary>
    Task WithdrawAsync(int candidateId, int jobApplicationId, CancellationToken ct);
}
