using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Data;
using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.Entities;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class ContactEnquiryRepository : IContactEnquiryRepository
{
    private readonly AppDbContext _db;

    public ContactEnquiryRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<ContactEnquiry>> ListAsync(ContactEnquiryFilterDto filter, CancellationToken ct)
    {
        var query = _db.ContactEnquiries.AsNoTracking();
        if (filter.Status is { } status)
        {
            query = query.Where(item => item.Status == status);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = SearchText.ToPattern(filter.Search);
            query = query.Where(item => EF.Functions.ILike(item.FullName, pattern)
                || EF.Functions.ILike(item.Company, pattern)
                || EF.Functions.ILike(item.Email, pattern)
                || EF.Functions.ILike(item.ServiceName, pattern)
                || EF.Functions.ILike(item.Message, pattern));
        }
        return query.OrderByDescending(item => item.CreatedAt).ThenByDescending(item => item.ContactEnquiryId).ToPageAsync(filter, ct);
    }

    public Task<ContactEnquiry?> GetByIdAsync(int contactEnquiryId, CancellationToken ct) =>
        _db.ContactEnquiries.FirstOrDefaultAsync(item => item.ContactEnquiryId == contactEnquiryId, ct);

    public Task AddAsync(ContactEnquiry enquiry, CancellationToken ct)
    {
        _db.ContactEnquiries.Add(enquiry);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(ContactEnquiry enquiry, CancellationToken ct)
    {
        if (_db.Entry(enquiry).State == EntityState.Detached)
        {
            _db.ContactEnquiries.Update(enquiry);
        }
        return _db.SaveChangesAsync(ct);
    }
}
