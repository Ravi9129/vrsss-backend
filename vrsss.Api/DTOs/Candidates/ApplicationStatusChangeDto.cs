namespace vrsss.Api.DTOs.Candidates;

public class ApplicationStatusChangeDto
{
    public string StatusName { get; set; } = "";
    public DateTimeOffset ChangedAt { get; set; }
}
