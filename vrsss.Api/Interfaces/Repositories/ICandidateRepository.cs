using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface ICandidateRepository
{
    /// <param name="email">Already in lower case.</param>
    Task<Candidate?> GetByEmailAsync(string email, CancellationToken ct);

    /// <summary>Tracked, so that only what was changed is saved.</summary>
    Task<Candidate?> GetActiveAsync(int candidateId, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    /// <summary>Active candidates who asked for job alerts.</summary>
    Task<List<Candidate>> ListWantingAlertsAsync(CancellationToken ct);
    Task AddAsync(Candidate candidate, CancellationToken ct);
    Task UpdateAsync(Candidate candidate, CancellationToken ct);
}
