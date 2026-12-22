using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IInterviewScorecardRepository
{
    Task<List<InterviewScorecard>> ListAsync(int interviewId, CancellationToken ct);
    Task<InterviewScorecard?> GetAsync(int interviewId, int reviewerId, CancellationToken ct);
    Task AddAsync(InterviewScorecard scorecard, CancellationToken ct);
    Task UpdateAsync(InterviewScorecard scorecard, CancellationToken ct);
}
