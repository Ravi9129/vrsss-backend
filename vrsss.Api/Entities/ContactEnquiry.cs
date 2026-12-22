using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

public class ContactEnquiry
{
    public int ContactEnquiryId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Company { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public EnquiryStatus Status { get; set; } = EnquiryStatus.New;

    /// <summary>What the team did about it; the sender never sees it.</summary>
    public string TeamNote { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
