using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IApplicationNoteRepository
{
    /// <summary>Newest first.</summary>
    Task<List<ApplicationNote>> ListAsync(int jobApplicationId, CancellationToken ct);
    Task AddAsync(ApplicationNote note, CancellationToken ct);
}
