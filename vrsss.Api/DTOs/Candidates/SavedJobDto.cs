using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;

namespace vrsss.Api.DTOs.Candidates;

public class SavedJobDto
{
    public PublicJobDto Job { get; set; } = null!;

    /// <summary>False when the job was closed after it was saved.</summary>
    public bool IsOpen { get; set; }
    public DateTimeOffset SavedAt { get; set; }
}
