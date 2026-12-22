namespace vrsss.Api.DTOs.Candidates;

/// <summary>The saved resume without its content.</summary>
public class CandidateResumeDto
{
    public string FileName { get; set; } = "";
    public DateTimeOffset UpdatedAt { get; set; }
}
