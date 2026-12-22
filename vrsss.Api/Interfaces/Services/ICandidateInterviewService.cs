using vrsss.Api.DTOs.Candidates;

namespace vrsss.Api.Interfaces.Services;

public interface ICandidateInterviewService
{
    /// <summary>The candidate confirms a coming interview or asks for another time.</summary>
    Task RespondAsync(int candidateId, int interviewId, RespondToInterviewDto dto, CancellationToken ct);
}
