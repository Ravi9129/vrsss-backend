namespace vrsss.Api.Entities;

/// <summary>A note of the team on an application. The candidate never sees it.</summary>
public class ApplicationNote
{
    public const int MaxTextLength = 2000;

    public int ApplicationNoteId { get; set; }
    public int JobApplicationId { get; set; }
    public string Text { get; set; } = "";

    /// <summary>Copied, so the note keeps its author when the team member leaves.</summary>
    public string AuthorName { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
