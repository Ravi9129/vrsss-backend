namespace vrsss.Api.Enums;

public enum OfferStatus
{
    Sent,
    Accepted,
    Declined,

    /// <summary>Taken back by the team, or ended because the candidate withdrew.</summary>
    Withdrawn
}
