using vrsss.Api.DTOs.Enquiries;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class EnquiryFactory : IEnquiryFactory
{
    public ContactEnquiry Create(SubmitEnquiryDto dto) => new()
    {
        FullName = dto.FullName.Trim(),
        Email = dto.Email.Trim(),
        Phone = dto.Phone,
        Company = dto.Company.Trim(),
        ServiceName = dto.ServiceName.Trim(),
        Subject = dto.EnquirySubject?.Trim() ?? "",
        Message = dto.EnquiryMsg.Trim()
    };
}
