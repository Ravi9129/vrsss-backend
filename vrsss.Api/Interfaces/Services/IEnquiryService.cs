using vrsss.Api.DTOs.Enquiries;

namespace vrsss.Api.Interfaces.Services;

public interface IEnquiryService
{
    Task<List<EnquiryDto>> ListAsync(CancellationToken ct);
    Task SubmitAsync(SubmitEnquiryDto dto, CancellationToken ct);
}
