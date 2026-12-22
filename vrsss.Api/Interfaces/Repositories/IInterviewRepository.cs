using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IInterviewRepository
{
    /// <summary>Interviews with their candidate and job. Past ones newest first, the others soonest first.</summary>
    Task<PagedResult<Interview>> ListAsync(InterviewFilterDto filter, CancellationToken ct);
    Task<InterviewCountsDto> CountAsync(CancellationToken ct);

    /// <summary>For the calendar: everything that starts in this time, soonest first.</summary>
    Task<List<Interview>> ListBetweenAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken ct);

    /// <summary>Coming interviews of this recruiter's candidates, and those where the name is the interviewer.</summary>
    Task<List<Interview>> ListForRecruiterAsync(int userId, string fullName, CancellationToken ct);

    /// <summary>Interviews of all applications of one candidate, soonest first.</summary>
    Task<List<Interview>> ListForCandidateAsync(int candidateId, CancellationToken ct);

    /// <summary>A scheduled interview at the same time with the same interviewer or the same candidate.</summary>
    Task<Interview?> FindClashAsync(Interview interview, string candidateEmail, CancellationToken ct);

    /// <summary>With its application and job.</summary>
    Task<Interview?> GetByIdAsync(int interviewId, CancellationToken ct);
    Task<Interview?> GetByMeetingCodeAsync(string meetingCode, CancellationToken ct);
    Task AddAsync(Interview interview, CancellationToken ct);
    Task UpdateAsync(Interview interview, CancellationToken ct);
    Task DeleteAsync(Interview interview, CancellationToken ct);
}
