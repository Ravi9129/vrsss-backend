using vrsss.Api.DTOs.ApplicationNotes;

namespace vrsss.Api.Interfaces.Services;

public interface IApplicationNoteService
{
    /// <summary>Newest first.</summary>
    Task<List<ApplicationNoteDto>> ListAsync(int jobApplicationId, CancellationToken ct);

    /// <param name="userId">The team member who writes the note.</param>
    Task<ApplicationNoteDto> AddAsync(int jobApplicationId, AddApplicationNoteDto dto, int userId, CancellationToken ct);
}
