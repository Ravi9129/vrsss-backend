using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Data;
using vrsss.Api.DTOs.Offers;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class OfferRepository : IOfferRepository
{
    private readonly AppDbContext _db;

    public OfferRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<Offer>> ListAsync(OfferFilterDto filter, CancellationToken ct)
    {
        var query = WithDetails().AsNoTracking();
        if (filter.Status is { } status)
        {
            query = query.Where(offer => offer.Status == status);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = SearchText.ToPattern(filter.Search);
            query = query.Where(offer => EF.Functions.ILike(offer.JobApplication.FullName, pattern)
                || EF.Functions.ILike(offer.JobApplication.Email, pattern)
                || EF.Functions.ILike(offer.JobApplication.RoleTitle, pattern));
        }
        return query.OrderByDescending(offer => offer.CreatedAt).ThenByDescending(offer => offer.OfferId).ToPageAsync(filter, ct);
    }

    public Task<List<Offer>> ListForCandidateAsync(int candidateId, CancellationToken ct) =>
        _db.Offers.AsNoTracking()
            .Where(offer => offer.JobApplication.CandidateId == candidateId)
            .OrderByDescending(offer => offer.CreatedAt)
            .ToListAsync(ct);

    public Task<Offer?> GetByIdAsync(int offerId, CancellationToken ct) =>
        WithDetails().FirstOrDefaultAsync(offer => offer.OfferId == offerId, ct);

    public Task<bool> HasRunningAsync(int jobApplicationId, int exceptOfferId, CancellationToken ct) =>
        _db.Offers.AnyAsync(offer => offer.JobApplicationId == jobApplicationId && offer.OfferId != exceptOfferId
            && (offer.Status == OfferStatus.Sent || offer.Status == OfferStatus.Accepted), ct);

    public Task AddAsync(Offer offer, CancellationToken ct)
    {
        _db.Offers.Add(offer);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Offer offer, CancellationToken ct)
    {
        if (_db.Entry(offer).State == EntityState.Detached)
        {
            _db.Offers.Update(offer);
        }
        return _db.SaveChangesAsync(ct);
    }

    private IQueryable<Offer> WithDetails() =>
        _db.Offers.Include(offer => offer.JobApplication).ThenInclude(application => application.Job);
}
