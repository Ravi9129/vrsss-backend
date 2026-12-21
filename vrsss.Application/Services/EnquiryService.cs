using vrsss.Application.DTOs.Enquiries;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Application.Mappings;

namespace vrsss.Application.Services;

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
