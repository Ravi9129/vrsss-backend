namespace vrsss.Api.Entities;

/// <summary>The resume a candidate keeps on the profile, used for every one-click application.</summary>
public class CandidateResume
{
    public int CandidateResumeId { get; set; }
    public int CandidateId { get; set; }
    public string FileName { get; set; } = "";
    public byte[] Content { get; set; } = [];
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
