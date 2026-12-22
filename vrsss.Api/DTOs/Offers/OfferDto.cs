using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Offers;

public class OfferDto
{
    public int OfferId { get; set; }
    public int JobApplicationId { get; set; }
    public string CandidateName { get; set; } = "";
    public string CandidateEmail { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public string Ctc { get; set; } = "";
    public DateOnly JoiningDate { get; set; }
    public string Notes { get; set; } = "";
    public OfferStatus Status { get; set; }
    public string ResponseNote { get; set; } = "";
    public DateTimeOffset? RespondedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
