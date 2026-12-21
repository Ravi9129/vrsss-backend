using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class InterviewRepository : IInterviewRepository
{
    private readonly AppDbContext _db;

    public InterviewRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Interview>> ListAsync(CancellationToken ct) =>
        _db.Interviews.AsNoTracking()
            .Include(interview => interview.JobApplication)
            .ThenInclude(application => application.Job)
            .OrderBy(interview => interview.ScheduledAt)
            .ToListAsync(ct);

    public Task<List<Interview>> ListForCandidateAsync(int candidateId, CancellationToken ct) =>
        _db.Interviews.AsNoTracking()
            .Where(interview => interview.JobApplication.CandidateId == candidateId)
            .OrderBy(interview => interview.ScheduledAt)
            .ToListAsync(ct);

    public Task<Interview?> GetByIdAsync(int interviewId, CancellationToken ct) =>
        _db.Interviews.FirstOrDefaultAsync(interview => interview.InterviewId == interviewId, ct);

    public Task AddAsync(Interview interview, CancellationToken ct)
    {
        _db.Interviews.Add(interview);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Interview interview, CancellationToken ct)
    {
        if (_db.Entry(interview).State == EntityState.Detached)
        {
            _db.Interviews.Update(interview);
        }
        return _db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(Interview interview, CancellationToken ct)
    {
        _db.Interviews.Remove(interview);
        return _db.SaveChangesAsync(ct);
    }
}
