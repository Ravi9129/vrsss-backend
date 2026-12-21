using vrsss.Application.DTOs.Enquiries;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Factories;

public interface IEnquiryFactory
{
    ContactEnquiry Create(SubmitEnquiryDto dto);
}
