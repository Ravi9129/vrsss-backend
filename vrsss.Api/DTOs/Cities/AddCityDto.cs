using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.Cities;

public class AddCityDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";
}
