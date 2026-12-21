using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IInterviewRepository
{
    /// <summary>Interviews with their candidate and job, soonest first.</summary>
    Task<List<Interview>> ListAsync(CancellationToken ct);
    /// <summary>Interviews of all applications of one candidate, soonest first.</summary>
    Task<List<Interview>> ListForCandidateAsync(int candidateId, CancellationToken ct);

    Task<Interview?> GetByIdAsync(int interviewId, CancellationToken ct);
    Task AddAsync(Interview interview, CancellationToken ct);
    Task UpdateAsync(Interview interview, CancellationToken ct);
    Task DeleteAsync(Interview interview, CancellationToken ct);
}
