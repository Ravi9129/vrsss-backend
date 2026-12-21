using System.ComponentModel.DataAnnotations;

namespace vrsss.Application.DTOs.Cities;

public class AddCityDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";
}
