using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class ContactEnquiryMappings
{
    public static ContactEnquiryDto ToDto(this ContactEnquiry enquiry) => new()
    {
        ContactEnquiryId = enquiry.ContactEnquiryId,
        FullName = enquiry.FullName,
        Email = enquiry.Email,
        Phone = enquiry.Phone,
        Company = enquiry.Company,
        ServiceName = enquiry.ServiceName,
        EnquiryMsg = enquiry.Message,
        EnquirySubject = enquiry.Subject,
        Status = enquiry.Status,
        TeamNote = enquiry.TeamNote,
        SubmittedAt = enquiry.CreatedAt
    };
}
