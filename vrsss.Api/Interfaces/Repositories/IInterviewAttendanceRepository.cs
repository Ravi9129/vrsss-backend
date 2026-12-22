using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IInterviewAttendanceRepository
{
    Task<List<InterviewAttendance>> ListAsync(int interviewId, CancellationToken ct);
    Task AddAsync(InterviewAttendance attendance, CancellationToken ct);
    Task SetLeftAsync(int interviewAttendanceId, DateTimeOffset leftAt, CancellationToken ct);
}
