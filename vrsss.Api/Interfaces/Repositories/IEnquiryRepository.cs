using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IEnquiryRepository : IRepository<ContactEnquiry>
{
    /// <summary>Newest first.</summary>
    Task<List<ContactEnquiry>> ListAsync(CancellationToken ct);
}
