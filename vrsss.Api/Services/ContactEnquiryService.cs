using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class ContactEnquiryService : IContactEnquiryService
{
    private readonly IContactEnquiryRepository _contactEnquiryRepository;
    private readonly IContactEnquiryFactory _contactEnquiryFactory;

    public ContactEnquiryService(IContactEnquiryRepository contactEnquiryRepository, IContactEnquiryFactory contactEnquiryFactory)
    {
        _contactEnquiryRepository = contactEnquiryRepository;
        _contactEnquiryFactory = contactEnquiryFactory;
    }

    public async Task<List<ContactEnquiryDto>> ListAsync(CancellationToken ct) =>
        (await _contactEnquiryRepository.ListAsync(ct)).ConvertAll(enquiry => enquiry.ToDto());

    public Task SubmitAsync(SubmitContactEnquiryDto dto, CancellationToken ct) =>
        _contactEnquiryRepository.AddAsync(_contactEnquiryFactory.Create(dto), ct);
}
