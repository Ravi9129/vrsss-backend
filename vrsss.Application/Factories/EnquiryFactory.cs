using vrsss.Application.DTOs.Enquiries;
using vrsss.Application.Interfaces.Factories;
using vrsss.Domain.Entities;

namespace vrsss.Application.Factories;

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
