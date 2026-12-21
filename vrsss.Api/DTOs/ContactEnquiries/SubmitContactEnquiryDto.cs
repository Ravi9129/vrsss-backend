using System.ComponentModel.DataAnnotations;
using vrsss.Api.Interfaces.Forms;

namespace vrsss.Api.DTOs.ContactEnquiries;

public class SubmitContactEnquiryDto : IBotCheckedForm
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = "";

    [Required]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a 10-digit phone number.")]
    public string Phone { get; set; } = "";

    [Required]
    [MaxLength(200)]
    public string Company { get; set; } = "";

    [Required]
    [MaxLength(150)]
    public string ServiceName { get; set; } = "";

    [Required]
    [MaxLength(5000)]
    public string EnquiryMsg { get; set; } = "";

    [MaxLength(200)]
    public string? EnquirySubject { get; set; }

    public string? BotCheck { get; set; }
}
