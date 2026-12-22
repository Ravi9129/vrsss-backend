using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Interviews;

namespace vrsss.Api.Interfaces.Services;

public interface IInterviewService
{
    Task<PagedResult<InterviewDto>> ListAsync(InterviewFilterDto filter, CancellationToken ct);
    Task<InterviewCountsDto> CountAsync(CancellationToken ct);

    /// <summary>Both days included, at most 62 days.</summary>
    Task<List<InterviewDto>> ListCalendarAsync(DateOnly from, DateOnly to, CancellationToken ct);

    /// <summary>Who joined the video room.</summary>
    Task<List<InterviewAttendanceDto>> ListAttendanceAsync(int interviewId, CancellationToken ct);

    Task CreateAsync(SaveInterviewDto dto, CancellationToken ct);
    Task UpdateAsync(int interviewId, SaveInterviewDto dto, CancellationToken ct);
    Task DeleteAsync(int interviewId, CancellationToken ct);
}
