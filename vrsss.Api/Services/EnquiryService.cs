using vrsss.Api.DTOs.Enquiries;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class EnquiryService : IEnquiryService
{
    private readonly IEnquiryRepository _enquiries;
    private readonly IEnquiryFactory _factory;

    public EnquiryService(IEnquiryRepository enquiries, IEnquiryFactory factory)
    {
        _enquiries = enquiries;
        _factory = factory;
    }

    public async Task<List<EnquiryDto>> ListAsync(CancellationToken ct) =>
        (await _enquiries.ListAsync(ct)).ConvertAll(enquiry => enquiry.ToDto());

    public async Task SubmitAsync(SubmitEnquiryDto dto, CancellationToken ct)
    {
        // People never see this field, so a value means a bot filled the form.
        if (!string.IsNullOrEmpty(dto.BotCheck))
        {
            return;
        }

        await _enquiries.AddAsync(_factory.Create(dto), ct);
    }
}
