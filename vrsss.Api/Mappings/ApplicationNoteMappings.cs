using vrsss.Api.DTOs.ApplicationNotes;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class ApplicationNoteMappings
{
    public static ApplicationNoteDto ToDto(this ApplicationNote note) => new()
    {
        ApplicationNoteId = note.ApplicationNoteId,
        Text = note.Text,
        AuthorName = note.AuthorName,
        CreatedAt = note.CreatedAt
    };
}
