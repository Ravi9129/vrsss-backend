using vrsss.Application.DTOs.Enquiries;
using vrsss.Domain.Entities;

namespace vrsss.Application.Mappings;

public static class EnquiryMappings
{
    public static EnquiryDto ToDto(this ContactEnquiry enquiry) => new()
    {
        Id = enquiry.Id,
        FullName = enquiry.FullName,
        Email = enquiry.Email,
        Phone = enquiry.Phone,
        Company = enquiry.Company,
        ServiceName = enquiry.ServiceName,
        EnquiryMsg = enquiry.Message,
        EnquirySubject = enquiry.Subject,
        SubmittedAt = enquiry.CreatedAt
    };
}
