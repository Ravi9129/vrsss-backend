using vrsss.Api.DTOs.Enquiries;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IEnquiryFactory
{
    ContactEnquiry Create(SubmitEnquiryDto dto);
}
