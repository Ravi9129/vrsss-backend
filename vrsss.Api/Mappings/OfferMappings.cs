using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.Offers;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class OfferMappings
{
    public static OfferDto ToDto(this Offer offer) => new()
    {
        OfferId = offer.OfferId,
        JobApplicationId = offer.JobApplicationId,
        CandidateName = offer.JobApplication.FullName,
        CandidateEmail = offer.JobApplication.Email,
        JobTitle = offer.JobApplication.Job?.Title ?? offer.JobApplication.RoleTitle,
        Ctc = offer.Ctc,
        JoiningDate = offer.JoiningDate,
        Notes = offer.Notes,
        Status = offer.Status,
        ResponseNote = offer.ResponseNote,
        RespondedAt = offer.RespondedAt,
        CreatedAt = offer.CreatedAt
    };

    public static CandidateOfferDto ToCandidateDto(this Offer offer) => new()
    {
        OfferId = offer.OfferId,
        Ctc = offer.Ctc,
        JoiningDate = offer.JoiningDate,
        Notes = offer.Notes,
        Status = offer.Status,
        RespondedAt = offer.RespondedAt
    };
}
