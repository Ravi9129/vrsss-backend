using vrsss.Domain.Common;

namespace vrsss.Domain.Entities;

/// <summary>The uploaded file. It has its own table so that lists of applications never load the files.</summary>
public class Resume : BaseEntity
{
    public const int MaxBytes = 5 * 1024 * 1024;

    public int JobApplicationId { get; set; }
    public byte[] Content { get; set; } = [];
}
