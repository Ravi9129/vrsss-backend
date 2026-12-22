using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Offers;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IOfferRepository
{
    /// <summary>With candidate and job, newest first.</summary>
    Task<PagedResult<Offer>> ListAsync(OfferFilterDto filter, CancellationToken ct);
    Task<List<Offer>> ListForCandidateAsync(int candidateId, CancellationToken ct);
    Task<Offer?> GetByIdAsync(int offerId, CancellationToken ct);

    /// <summary>True when the application has a sent or accepted offer.</summary>
    Task<bool> HasRunningAsync(int jobApplicationId, int exceptOfferId, CancellationToken ct);
    Task AddAsync(Offer offer, CancellationToken ct);
    Task UpdateAsync(Offer offer, CancellationToken ct);
}
