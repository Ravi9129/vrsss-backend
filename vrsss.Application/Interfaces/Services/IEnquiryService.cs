using vrsss.Application.DTOs.Enquiries;

namespace vrsss.Application.Interfaces.Services;

public interface IEnquiryService
{
    Task<List<EnquiryDto>> ListAsync(CancellationToken ct);
    Task SubmitAsync(SubmitEnquiryDto dto, CancellationToken ct);
}
