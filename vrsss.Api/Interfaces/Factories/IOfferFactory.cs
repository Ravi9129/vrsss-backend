using vrsss.Api.DTOs.Offers;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IOfferFactory
{
    Offer Create(SaveOfferDto dto, JobApplication application);

    /// <summary>The candidate of an offer never changes.</summary>
    void Apply(Offer offer, SaveOfferDto dto);
}
