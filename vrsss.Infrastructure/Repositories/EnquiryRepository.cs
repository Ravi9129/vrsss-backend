using Microsoft.EntityFrameworkCore;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Domain.Entities;
using vrsss.Infrastructure.Persistence;

namespace vrsss.Infrastructure.Repositories;

public class EnquiryRepository : Repository<ContactEnquiry>, IEnquiryRepository
{
    public EnquiryRepository(AppDbContext db)
        : base(db)
    {
    }

    public Task<List<ContactEnquiry>> ListAsync(CancellationToken ct) =>
        Set.AsNoTracking().OrderByDescending(item => item.CreatedAt).ToListAsync(ct);
}
