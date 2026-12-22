using System.ComponentModel.DataAnnotations;
using vrsss.Api.Common.Validation;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Offers;

public class SaveOfferDto
{
    public int JobApplicationId { get; set; }

    [Required(ErrorMessage = "Enter the CTC.")]
    [MaxLength(100)]
    public string Ctc { get; set; } = "";

    [Required(ErrorMessage = "Choose the joining date.")]
    [UsualDate]
    public DateOnly? JoiningDate { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    /// <summary>The team sets it for candidates who answer by phone.</summary>
    [EnumDataType(typeof(OfferStatus), ErrorMessage = "Select a status.")]
    public OfferStatus Status { get; set; }
}
