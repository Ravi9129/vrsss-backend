namespace vrsss.Api.Entities;

/// <summary>One step in the history of an application, shown to the candidate as a timeline.</summary>
public class ApplicationStatusChange
{
    public int ApplicationStatusChangeId { get; set; }
    public int JobApplicationId { get; set; }
    public string StatusName { get; set; } = "";
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
}
