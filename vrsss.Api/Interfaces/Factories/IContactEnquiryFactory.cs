using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IContactEnquiryFactory
{
    ContactEnquiry Create(SubmitContactEnquiryDto dto);
}
