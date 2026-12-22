using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

/// <summary>A job offer to a candidate.</summary>
public class Offer
{
    public int OfferId { get; set; }
    public int JobApplicationId { get; set; }
    public JobApplication JobApplication { get; set; } = null!;

    /// <summary>As written in the offer, such as "12 LPA".</summary>
    public string Ctc { get; set; } = "";
    public DateOnly JoiningDate { get; set; }

    /// <summary>Terms that the candidate reads.</summary>
    public string Notes { get; set; } = "";
    public OfferStatus Status { get; set; } = OfferStatus.Sent;
    public string ResponseNote { get; set; } = "";
    public DateTimeOffset? RespondedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
