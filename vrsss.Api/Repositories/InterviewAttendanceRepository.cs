using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class InterviewAttendanceRepository : IInterviewAttendanceRepository
{
    private readonly AppDbContext _db;

    public InterviewAttendanceRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<InterviewAttendance>> ListAsync(int interviewId, CancellationToken ct) =>
        _db.InterviewAttendances.AsNoTracking()
            .Where(attendance => attendance.InterviewId == interviewId)
            .OrderBy(attendance => attendance.JoinedAt)
            .ToListAsync(ct);

    public Task AddAsync(InterviewAttendance attendance, CancellationToken ct)
    {
        _db.InterviewAttendances.Add(attendance);
        return _db.SaveChangesAsync(ct);
    }

    public Task SetLeftAsync(int interviewAttendanceId, DateTimeOffset leftAt, CancellationToken ct) =>
        _db.InterviewAttendances.Where(attendance => attendance.InterviewAttendanceId == interviewAttendanceId)
            .ExecuteUpdateAsync(update => update.SetProperty(attendance => attendance.LeftAt, leftAt), ct);
}
