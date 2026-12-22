namespace vrsss.Api.DTOs.ApplicationNotes;

public class ApplicationNoteDto
{
    public int ApplicationNoteId { get; set; }
    public string Text { get; set; } = "";
    public string AuthorName { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
}
