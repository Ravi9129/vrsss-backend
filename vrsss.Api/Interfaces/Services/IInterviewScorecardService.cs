using vrsss.Api.DTOs.Interviews;

namespace vrsss.Api.Interfaces.Services;

public interface IInterviewScorecardService
{
    Task<List<InterviewScorecardDto>> ListAsync(int interviewId, CancellationToken ct);

    /// <summary>Each reviewer has one scorecard per interview; saving again changes it.</summary>
    Task SaveAsync(int interviewId, SaveInterviewScorecardDto dto, int reviewerId, CancellationToken ct);
}
