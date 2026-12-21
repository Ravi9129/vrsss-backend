using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.Cities;

public class SaveCityDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";
}
