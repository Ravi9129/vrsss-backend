using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class EnquiryRepository : Repository<ContactEnquiry>, IEnquiryRepository
{
    public EnquiryRepository(AppDbContext db)
        : base(db)
    {
    }

    public Task<List<ContactEnquiry>> ListAsync(CancellationToken ct) =>
        Set.AsNoTracking().OrderByDescending(item => item.CreatedAt).ToListAsync(ct);
}
