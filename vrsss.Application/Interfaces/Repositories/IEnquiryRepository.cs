using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Repositories;

public interface IEnquiryRepository : IRepository<ContactEnquiry>
{
    /// <summary>Newest first.</summary>
    Task<List<ContactEnquiry>> ListAsync(CancellationToken ct);
}
