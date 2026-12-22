using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IContactEnquiryRepository
{
    /// <summary>Newest first.</summary>
    Task<PagedResult<ContactEnquiry>> ListAsync(ContactEnquiryFilterDto filter, CancellationToken ct);
    Task<ContactEnquiry?> GetByIdAsync(int contactEnquiryId, CancellationToken ct);
    Task AddAsync(ContactEnquiry enquiry, CancellationToken ct);
    Task UpdateAsync(ContactEnquiry enquiry, CancellationToken ct);
}
