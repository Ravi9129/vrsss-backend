using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Services;

/// <summary>Tells the candidate and the team about an offer, by email and on open pages.</summary>
public interface IOfferNotifier
{
    Task SentAsync(Offer offer, CancellationToken ct);

    /// <summary>The team changed the offer or its status itself.</summary>
    Task ChangedAsync(Offer offer);
    Task AnsweredAsync(Offer offer, CancellationToken ct);
}
