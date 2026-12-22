using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

/// <summary>One value of a dropdown. Jobs, applications and enquiries copy the text, so changing it never changes them.</summary>
public class JobMaster
{
    public int JobMasterId { get; set; }
    public JobMasterKind Kind { get; set; }
    public string Name { get; set; } = "";

    /// <summary>Only for an application status: whether it ends the application as a hire or a rejection.</summary>
    public ApplicationOutcome Outcome { get; set; } = ApplicationOutcome.InProgress;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
