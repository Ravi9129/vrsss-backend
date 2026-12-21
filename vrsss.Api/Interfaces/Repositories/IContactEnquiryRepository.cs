using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IContactEnquiryRepository
{
    /// <summary>Newest first.</summary>
    Task<List<ContactEnquiry>> ListAsync(CancellationToken ct);

    Task AddAsync(ContactEnquiry enquiry, CancellationToken ct);
}
