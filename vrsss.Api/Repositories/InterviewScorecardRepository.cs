using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class InterviewScorecardRepository : IInterviewScorecardRepository
{
    private readonly AppDbContext _db;

    public InterviewScorecardRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<InterviewScorecard>> ListAsync(int interviewId, CancellationToken ct) =>
        _db.InterviewScorecards.AsNoTracking()
            .Where(scorecard => scorecard.InterviewId == interviewId)
            .OrderByDescending(scorecard => scorecard.UpdatedAt)
            .ToListAsync(ct);

    public Task<InterviewScorecard?> GetAsync(int interviewId, int reviewerId, CancellationToken ct) =>
        _db.InterviewScorecards.FirstOrDefaultAsync(
            scorecard => scorecard.InterviewId == interviewId && scorecard.ReviewerId == reviewerId, ct);

    public Task AddAsync(InterviewScorecard scorecard, CancellationToken ct)
    {
        _db.InterviewScorecards.Add(scorecard);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(InterviewScorecard scorecard, CancellationToken ct)
    {
        if (_db.Entry(scorecard).State == EntityState.Detached)
        {
            _db.InterviewScorecards.Update(scorecard);
        }
        return _db.SaveChangesAsync(ct);
    }
}
