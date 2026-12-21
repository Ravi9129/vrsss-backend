using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class ContactEnquiryRepository : IContactEnquiryRepository
{
    private readonly AppDbContext _db;

    public ContactEnquiryRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<ContactEnquiry>> ListAsync(CancellationToken ct) =>
        _db.ContactEnquiries.AsNoTracking().OrderByDescending(item => item.CreatedAt).ToListAsync(ct);

    public Task AddAsync(ContactEnquiry enquiry, CancellationToken ct)
    {
        _db.ContactEnquiries.Add(enquiry);
        return _db.SaveChangesAsync(ct);
    }
}
