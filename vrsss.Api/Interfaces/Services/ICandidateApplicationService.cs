using vrsss.Api.DTOs.Candidates;

namespace vrsss.Api.Interfaces.Services;

public interface ICandidateApplicationService
{
    /// <summary>Applications the candidate made while signed in, with status history and interviews.</summary>
    Task<List<CandidateApplicationDto>> ListMineAsync(int candidateId, CancellationToken ct);
}
