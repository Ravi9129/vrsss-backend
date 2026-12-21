using vrsss.Api.DTOs.ContactEnquiries;

namespace vrsss.Api.Interfaces.Services;

public interface IContactEnquiryService
{
    Task<List<ContactEnquiryDto>> ListAsync(CancellationToken ct);
    Task SubmitAsync(SubmitContactEnquiryDto dto, CancellationToken ct);
}
