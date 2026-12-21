namespace vrsss.Api.Entities;

/// <summary>The uploaded file. It has its own table so that lists of applications never load the files.</summary>
public class Resume
{
    public const int MaxBytes = 5 * 1024 * 1024;
    public const int MaxNameLength = 260;

    public int ResumeId { get; set; }
    public int JobApplicationId { get; set; }
    public byte[] Content { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
