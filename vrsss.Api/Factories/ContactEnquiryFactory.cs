using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class ContactEnquiryFactory : IContactEnquiryFactory
{
    public ContactEnquiry Create(SubmitContactEnquiryDto dto) => new()
    {
        FullName = dto.FullName.Trim(),
        Email = dto.Email.Trim(),
        Phone = dto.Phone,
        Company = dto.Company.Trim(),
        ServiceName = dto.ServiceName.Trim(),
        Subject = dto.EnquirySubject?.Trim() ?? "",
        Message = dto.EnquiryMsg.Trim()
    };

    public void Apply(ContactEnquiry enquiry, FollowUpContactEnquiryDto dto)
    {
        enquiry.Status = dto.Status!.Value;
        enquiry.TeamNote = dto.TeamNote?.Trim() ?? "";
    }
}
