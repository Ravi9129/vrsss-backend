using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class CandidateRepository : ICandidateRepository
{
    private readonly AppDbContext _db;

    public CandidateRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Candidate?> GetByEmailAsync(string email, CancellationToken ct) =>
        _db.Candidates.FirstOrDefaultAsync(candidate => candidate.Email == email, ct);

    public Task<Candidate?> GetActiveAsync(int candidateId, CancellationToken ct) =>
        _db.Candidates.FirstOrDefaultAsync(candidate => candidate.CandidateId == candidateId && candidate.IsActive, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
        _db.Candidates.AnyAsync(candidate => candidate.Email == email, ct);

    public Task<List<Candidate>> ListWantingAlertsAsync(CancellationToken ct) =>
        _db.Candidates.AsNoTracking().Where(candidate => candidate.IsActive && candidate.WantsJobAlerts).ToListAsync(ct);

    public Task AddAsync(Candidate candidate, CancellationToken ct)
    {
        _db.Candidates.Add(candidate);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Candidate candidate, CancellationToken ct)
    {
        if (_db.Entry(candidate).State == EntityState.Detached)
        {
            _db.Candidates.Update(candidate);
        }
        return _db.SaveChangesAsync(ct);
    }
}
