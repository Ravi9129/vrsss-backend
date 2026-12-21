using System.ComponentModel.DataAnnotations;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Clients;

public class SaveClientDto
{
    [Required(ErrorMessage = "Enter the company name.")]
    [MaxLength(200)]
    public string ClientName { get; set; } = "";

    [Required(ErrorMessage = "Select an industry.")]
    [MaxLength(100)]
    public string Industry { get; set; } = "";

    [Required(ErrorMessage = "Enter the contact person.")]
    [MaxLength(150)]
    public string ContactPerson { get; set; } = "";

    [Required(ErrorMessage = "Enter an email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [MaxLength(200)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter a phone number.")]
    [RegularExpression(@"^[0-9+\-\s]{7,20}$", ErrorMessage = "Enter a valid phone number.")]
    public string Phone { get; set; } = "";

    public int CityId { get; set; }

    [MaxLength(200)]
    public string? Website { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [EnumDataType(typeof(ClientStatus), ErrorMessage = "Select a status.")]
    public ClientStatus Status { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }
}
