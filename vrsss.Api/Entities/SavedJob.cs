namespace vrsss.Api.Entities;

/// <summary>A job that a candidate marked to look at later.</summary>
public class SavedJob
{
    public int SavedJobId { get; set; }
    public int CandidateId { get; set; }
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
