using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.Offers;

namespace vrsss.Api.Interfaces.Services;

public interface IOfferService
{
    Task<PagedResult<OfferDto>> ListAsync(OfferFilterDto filter, CancellationToken ct);
    Task CreateAsync(SaveOfferDto dto, CancellationToken ct);
    Task UpdateAsync(int offerId, SaveOfferDto dto, CancellationToken ct);

    /// <summary>The candidate accepts or declines on the website.</summary>
    Task RespondAsync(int candidateId, int offerId, RespondToOfferDto dto, CancellationToken ct);
}
