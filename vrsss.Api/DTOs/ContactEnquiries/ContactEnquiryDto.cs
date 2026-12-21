namespace vrsss.Api.DTOs.ContactEnquiries;

public class ContactEnquiryDto
{
    public int ContactEnquiryId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Company { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public string EnquiryMsg { get; set; } = "";
    public string EnquirySubject { get; set; } = "";
    public DateTimeOffset SubmittedAt { get; set; }
}
