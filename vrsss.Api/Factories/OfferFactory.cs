using vrsss.Api.DTOs.Offers;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class OfferFactory : IOfferFactory
{
    public Offer Create(SaveOfferDto dto, JobApplication application)
    {
        var offer = new Offer { JobApplicationId = application.JobApplicationId, JobApplication = application };
        Apply(offer, dto);
        return offer;
    }

    public void Apply(Offer offer, SaveOfferDto dto)
    {
        offer.Ctc = dto.Ctc.Trim();
        offer.JoiningDate = dto.JoiningDate!.Value;
        offer.Notes = dto.Notes?.Trim() ?? "";
        offer.Status = dto.Status;
    }
}
