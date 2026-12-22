using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class ApplicationNoteRepository : IApplicationNoteRepository
{
    private readonly AppDbContext _db;

    public ApplicationNoteRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<ApplicationNote>> ListAsync(int jobApplicationId, CancellationToken ct) =>
        _db.ApplicationNotes.AsNoTracking()
            .Where(note => note.JobApplicationId == jobApplicationId)
            .OrderByDescending(note => note.CreatedAt)
            .ToListAsync(ct);

    public Task AddAsync(ApplicationNote note, CancellationToken ct)
    {
        _db.ApplicationNotes.Add(note);
        return _db.SaveChangesAsync(ct);
    }
}
