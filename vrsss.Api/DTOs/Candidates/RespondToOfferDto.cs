using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.Candidates;

public class RespondToOfferDto
{
    [Required(ErrorMessage = "Accept or decline the offer.")]
    public bool? Accept { get; set; }

    [MaxLength(1000)]
    public string? Note { get; set; }
}
