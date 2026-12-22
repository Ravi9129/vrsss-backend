using System.ComponentModel.DataAnnotations;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.ContactEnquiries;

/// <summary>What the team fills in on an enquiry.</summary>
public class FollowUpContactEnquiryDto
{
    [Required(ErrorMessage = "Select a status.")]
    [EnumDataType(typeof(EnquiryStatus), ErrorMessage = "Select a status from the list.")]
    public EnquiryStatus? Status { get; set; }

    [MaxLength(2000, ErrorMessage = "The note is too long.")]
    public string? TeamNote { get; set; }
}
