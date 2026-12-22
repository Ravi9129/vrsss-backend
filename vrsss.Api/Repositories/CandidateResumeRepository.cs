using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class CandidateResumeRepository : ICandidateResumeRepository
{
    private readonly AppDbContext _db;

    public CandidateResumeRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<CandidateResume?> GetAsync(int candidateId, CancellationToken ct) =>
        _db.CandidateResumes.AsNoTracking().FirstOrDefaultAsync(resume => resume.CandidateId == candidateId, ct);

    public Task<CandidateResumeDto?> GetDetailsAsync(int candidateId, CancellationToken ct) =>
        _db.CandidateResumes.Where(resume => resume.CandidateId == candidateId)
            .Select(resume => new CandidateResumeDto { FileName = resume.FileName, UpdatedAt = resume.UpdatedAt })
            .FirstOrDefaultAsync(ct);

    public async Task SaveAsync(CandidateResume resume, CancellationToken ct)
    {
        var existing = await _db.CandidateResumes.FirstOrDefaultAsync(item => item.CandidateId == resume.CandidateId, ct);
        if (existing is null)
        {
            _db.CandidateResumes.Add(resume);
        }
        else
        {
            existing.FileName = resume.FileName;
            existing.Content = resume.Content;
            existing.UpdatedAt = resume.UpdatedAt;
        }
        await _db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(int candidateId, CancellationToken ct) =>
        _db.CandidateResumes.Where(resume => resume.CandidateId == candidateId).ExecuteDeleteAsync(ct);
}
