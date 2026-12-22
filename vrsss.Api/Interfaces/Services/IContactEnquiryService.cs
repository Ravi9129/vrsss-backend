using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ContactEnquiries;

namespace vrsss.Api.Interfaces.Services;

public interface IContactEnquiryService
{
    Task<PagedResult<ContactEnquiryDto>> ListAsync(ContactEnquiryFilterDto filter, CancellationToken ct);
    Task SubmitAsync(SubmitContactEnquiryDto dto, CancellationToken ct);

    /// <summary>Saves the status and note of the team.</summary>
    Task FollowUpAsync(int contactEnquiryId, FollowUpContactEnquiryDto dto, CancellationToken ct);
}
