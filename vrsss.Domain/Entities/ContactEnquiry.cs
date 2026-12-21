using vrsss.Domain.Common;

namespace vrsss.Domain.Entities;

public class ContactEnquiry : BaseEntity
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Company { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
}
