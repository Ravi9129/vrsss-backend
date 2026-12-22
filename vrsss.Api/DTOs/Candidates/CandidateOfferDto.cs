using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Candidates;

/// <summary>An offer as the candidate sees it.</summary>
public class CandidateOfferDto
{
    public int OfferId { get; set; }
    public string Ctc { get; set; } = "";
    public DateOnly JoiningDate { get; set; }
    public string Notes { get; set; } = "";
    public OfferStatus Status { get; set; }
    public DateTimeOffset? RespondedAt { get; set; }
}
