using vrsss.Api.DTOs.Interviews;

namespace vrsss.Api.Interfaces.Services;

public interface IInterviewService
{
    Task<List<InterviewDto>> ListAsync(CancellationToken ct);

    Task CreateAsync(SaveInterviewDto dto, CancellationToken ct);
    Task UpdateAsync(int interviewId, SaveInterviewDto dto, CancellationToken ct);
    Task DeleteAsync(int interviewId, CancellationToken ct);
}
