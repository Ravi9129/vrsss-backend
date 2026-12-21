using vrsss.Application.DTOs;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Factories;

public interface IEnquiryFactory
{
    ContactEnquiry Create(SubmitEnquiryDto dto);
}
